using HotelStatistics.Tools;
using HotelStatistics.Tools.DBModel;
using HotelStatistics.Tools.Model;
using HotelStatistics.WebApi.DataModel;
using HotelStatistics.WebApi.Utils;
using Quartz;
using System.Linq;

namespace HotelStatistics.WebApi.Jobs
{
    [DisallowConcurrentExecution] // 防止并发执行
    public class LongRunningJob : IJob
    {
        private readonly ILogger<LongRunningJob> _logger;
        private static readonly SemaphoreSlim _semaphore = new(1, 1);

        public LongRunningJob(ILogger<LongRunningJob> logger)
        {
            _logger = logger;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            await _semaphore.WaitAsync();

            try
            {



                _logger.LogInformation("长期运行作业开始执行: {Now}", DateTime.Now);


                // 你的业务逻辑
                await ProcessLongRunningTask(context);

                _logger.LogInformation("长期运行作业执行完成: {Now}", DateTime.Now);

                // 记录下次执行时间
                var nextFireTime = context.Trigger?.GetNextFireTimeUtc();
                if (nextFireTime.HasValue)
                {
                    _logger.LogDebug("下次执行时间: {NextTime}",
                        nextFireTime.Value.ToLocalTime());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "长期运行作业执行失败");

                // 可以选择重试逻辑
                if (context.RefireCount < 3)
                {
                    var jobDetail = JobBuilder.Create<LongRunningJob>()
                        .WithIdentity(context.JobDetail.Key)
                        .Build();

                    context.Scheduler.RescheduleJob(
                        context.Trigger.Key,
                        context.Trigger);
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private async Task ProcessLongRunningTask(IJobExecutionContext context)
        {
            // 获取 JobDataMap 中的数据
            //var data = context.MergedJobDataMap;


            var requestFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "RequestJson", "ctGetHotelPriceCalendar.json");
            if (!System.IO.File.Exists(requestFilePath))
            {

                _logger.LogInformation("未找到请求体文件ctGetHotelPriceCalendar.json！", DateTime.Now);
                return;
            }
            var requestJson = System.IO.File.ReadAllText(requestFilePath);
            requestJson = requestJson.Replace("$dateStart$", DateTime.Now.ToString("yyyy-MM-dd")).Replace("$dateEnd$", DateTime.Now.AddMonths(1).AddDays(10).ToString("yyyy-MM-dd"));
            var url = "https://m.ctrip.com/restapi/soa2/28820/ctGetHotelPriceCalendar?_fxpcqlniredt=09031056217259711651&x-traceID=09031056217259711651-1774439245637-1726504";

            var isExp=await ApplicationData.CookieXieCheng.IsExpired();
            if (!isExp)
            {
                _logger.LogInformation("请更新登录凭证 3FE105195834.json！", DateTime.Now);
                return;
            }
            var insertDBdata = new System.Collections.Concurrent.ConcurrentBag<ShopPriceData>();
            var tasks = GlobalData.HotelIds.Select(async item =>
            {
                var requestData = requestJson.Replace("$hotelIds$", item.id);
                var response = await InterUtils.GetRespnseData(url, requestData, ApplicationData.CookieXieCheng.ToString());
                HotelPriceData? hotelPriceData = null;
                try
                {
                    hotelPriceData = System.Text.Json.JsonSerializer.Deserialize<HotelPriceData>(response);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"数据转换错误:{ex.Message} {{Now}}", DateTime.Now);
                    return;
                }

                if (hotelPriceData == null || hotelPriceData.HtlSpiderActionErrorCode == 203)
                {

                    _logger.LogError("请更新登录凭证  A2EF08034620 {Now}", DateTime.Now);
                    return;
                }

                if (hotelPriceData?.Data?.PriceCalendarInfos == null) return;
                var toddy = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
                for (var isd = toddy; isd < toddy.AddMonths(1).AddDays(10); isd = isd.AddDays(1))
                {
                    var p = hotelPriceData.Data.PriceCalendarInfos.FirstOrDefault(i => i.Date == isd);
                    if (p != null && p.MinPriceValue.HasValue)
                    {
                        insertDBdata.Add(new ShopPriceData()
                        {
                            ShopName = item.name,
                            ShopId = item.id,
                            Date = isd,
                            InsertDate = DateTime.Now,
                            Price = p.MinPriceValue.Value
                        });
                    }
                }
            });
            await Task.WhenAll(tasks);

            foreach (var item in insertDBdata)
            {
                await DBConnectionTools.Add(item);
            }
        }
    }
}
