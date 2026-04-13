using HotelStatistics.Tools;
using HotelStatistics.Tools.ResponseData;
using HotelStatistics.WebApi.Hubs;
using HotelStatistics.WebApi.Jobs;
using HotelStatistics.WebApi.Tools;
using Quartz;
using Serilog;
using Serilog.Events;

namespace HotelStatistics.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            ApplicationData.CookieCtrip.UpdateCookie();
            ApplicationData.CookieXieCheng.UpdateCookie();

            var builder = WebApplication.CreateBuilder(args);
            // 添加 Quartz
            builder.Services.AddQuartz(q =>
            {
                // 可选：配置线程池
                q.SchedulerId = "WebApiScheduler";
                q.SchedulerName = "Web API 后台调度器";

                // 配置线程池
                q.UseDefaultThreadPool(tp =>
                {
                    tp.MaxConcurrency = 10;
                });

                // 使用内存存储
                q.UseInMemoryStore();

                // 使用微软的 DI
                q.UseMicrosoftDependencyInjectionJobFactory();

                // 配置作业
                var longRunningJobKey = new JobKey("LongRunningJob");
                q.AddJob<LongRunningJob>(opts => opts
                    .WithIdentity(longRunningJobKey)
                    .StoreDurably()); // 持久化作业


                var getLoginStatusJobKey = new JobKey("GetLoginStatusJob");
                q.AddJob<GetLoginStatusJob>(opts => opts
                    .WithIdentity(getLoginStatusJobKey)
                    .StoreDurably()); // 持久化作业

                // 配置触发器
                q.AddTrigger(opts => opts
                    .ForJob(longRunningJobKey)
                    .WithIdentity("LongRunningJob-Trigger")
                    // 立即启动
//#if !DEBUG
                    .WithCronSchedule("0 0 12 * * ?")
//#endif
                    .StartNow());


                #region 推送登录的Cookie状态

                q.AddTrigger(opts => opts
                    .ForJob(getLoginStatusJobKey)
                    .WithIdentity("GetLoginStatusJob-Trigger-Now")
                    // 立即启动
                    .StartNow());

                q.AddTrigger(opts => opts
                    .ForJob(getLoginStatusJobKey)
                    .WithIdentity("GetLoginStatusJob-Trigger")
                    // 立即启动
                    .WithCronSchedule("0 30 * * * ?")
                    .StartNow());
                #endregion

                //q.AddTrigger(opts => opts
                //    .ForJob("CleanupJob")
                //    .WithIdentity("CleanupJob-Trigger")
                //    .WithCronSchedule("0 0 2 * * ?")); // 每天凌晨2点
            });
            // Add services to the container.
            builder.Services.AddQuartzHostedService(options =>
            {
                options.WaitForJobsToComplete = true;
                options.StartDelay = TimeSpan.FromSeconds(5); // 延迟启动
                options.AwaitApplicationStarted = true;
            });
            builder.Services.AddSignalR();

            builder.Services.AddControllers();


            builder.Host.UseSerilog((context, configuration) =>
                configuration.ReadFrom.Configuration(context.Configuration));
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()    // 允许所有来源
                          .AllowAnyMethod()    // 允许所有HTTP方法
                          .AllowAnyHeader();   // 允许所有请求头
                });
            });
            var app = builder.Build();

            app.MapHub<NotificationLoginHub>("/notificationLoginHub");
            // Configure the HTTP request pipeline.
            app.UseSerilogRequestLogging();
            app.UseAuthorization();
            app.UseCors("AllowAll");

            app.MapControllers();


            using (var scope = app.Services.CreateScope())
            {
                DownloadData._logger = scope.ServiceProvider.GetRequiredService<ILogger<DownloadData>>();
                DownloadData._logger.LogInformation("应用程序启动中...");
            }
            app.Run();
        }
    }
}
