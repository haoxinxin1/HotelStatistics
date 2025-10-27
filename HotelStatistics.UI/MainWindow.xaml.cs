using System;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HotelStatistics.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            var name = this.nameBox.Text;
            var pwd = this.pwdBox.Text;

            //if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pwd))
            //{
            //    MessageBox.Show("未输出账号或密码");
            //    return;
            //}

            var random = new Random();
            using var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));
            httpClient.DefaultRequestHeaders.Add("User-Agent", string.Format("Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:{0}.0) Gecko/20100101 Firefox/{0}.0", random.Next((DateTime.Today.Year - 2012) * 10 - 10, (DateTime.Today.Year - 2012) * 10)));

            httpClient.DefaultRequestHeaders.Add("Cookie", "usertoken=e68e6066-3565-44b1-adb5-9de64daf323c");

            var url = "https://ebooking.ctrip.com/restapi/soa2/26353/getCommentList?_fxpcqlniredt=09031056217259711651&x-traceID=09031056217259711651-1760010785961-793565";


            var content = new StringContent("{\"reqHead\":{\"host\":\"ebooking.ctrip.com\",\"pathName\":\"/comment/commentList\",\"locale\":\"zh-CN\",\"release\":\"\",\"client\":{\"deviceType\":\"PC\",\"os\":\"Windows\",\"osVersion\":\"Windows 10\",\"clientId\":\"09031056217259711651\",\"screenWidth\":1920,\"screenHeight\":1080,\"isIn\":{\"ie\":false,\"chrome\":true,\"chrome49\":false,\"wechat\":false,\"firefox\":false,\"ios\":false,\"android\":false},\"isModernBrowser\":true,\"browser\":\"Chrome\",\"browserVersion\":\"141\",\"platform\":\"\",\"technology\":\"\"},\"ubt\":{\"pageid\":\"10650085973\",\"pvid\":5,\"sid\":4,\"vid\":\"1760008286671.8f6dzeyYRRlL\",\"fp\":\"68E79A-C4E5F8-B62611\",\"rmsToken\":\"fp=68E79A-C4E5F8-B62611&vid=1760008286671.8f6dzeyYRRlL&pageId=10650071865&r=6a0d47f154264ab69e632aee3598723d&ip=221.220.204.64&rg=fin&kpData=0_0_0&kpControl=0_0_0-0_0_0&kpEmp=0_0_0_0_0_0_0_0_0_0-0_0_0_0_0_0_0_0_0_0-0_0_0_0_0_0_0_0_0_0&screen=1920x1080&tz=+8&blang=zh-CN&oslang=zh-CN&ua=Mozilla%2F5.0%20(Windows%20NT%2010.0%3B%20Win64%3B%20x64)%20AppleWebKit%2F537.36%20(KHTML%2C%20like%20Gecko)%20Chrome%2F141.0.0.0%20Safari%2F537.36%20Edg%2F141.0.0.0&d=ebooking.ctrip.com&v=25&kpg=0_0_0_0_0_0_0_0_0_0&adblock=F&cck=F&ftoken=\"},\"gps\":{\"coord\":\"\",\"lat\":\"\",\"lng\":\"\",\"cid\":0,\"cnm\":\"\"},\"protocal\":\"https:\"},\"keyWord\":\"\",\"pageIndex\":1,\"commentStatus\":\"\",\"isNeedTranslate\":false,\"sortType\":0,\"catalogTab\":\"all\",\"pageSize\":10,\"needOrder\":true,\"endDate\":\"2025-10-03\",\"startDate\":\"2025-10-01\",\"channelSource\":\"1\",\"header\":{\"platform\":\"WEB\"}}", Encoding.UTF8, "application/json");
            var response = await httpClient.PostAsync(url, content);


            // 读取返回结果
            var responseContent = await response.Content.ReadAsStringAsync();

        }
    }
}