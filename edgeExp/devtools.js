/**
 * 酒店服务平台
 * @returns 
 */
function getCookies() {
    return new Promise((resolve, reject) => {
        var cookies = [
            { name: "EBK_CurrentLocale", value: "zh-CN" },
            { name: "CurrentLanguage", value: "SimpChinese" },
            { name: "UBT_VID", value: "" },
            { name: "GUID", value: "" },
            { name: "_RGUID", value: "" },
            //{name:"Hm_lvt_a8d6737197d542432f4ff4abc6e06384=1760010198; 
            { name: "MKT_CKID", value: "" },
            { name: "_ga", value: "" },
            { name: "ibulocale", value: "" },
            { name: "cookiePricesDisplayed", value: "" },
            { name: "_ga_9BZF483VNQ", value: "" },
            { name: "_ga_5DVRDQD429", value: "" },
            { name: "_ga_B77BES1Z8Z", value: "" },
            { name: "ibulanguage", value: "" },
            { name: "nfes_isSupportWebP", value: "" },
            { name: "_jzqco", value: "" },
            { name: "logintype", value: "" },
            { name: "randomkey", value: "" },
            { name: "usertoken", value: "" },
            { name: "usersign", value: "" },
            { name: "imislogin", value: "" },
            { name: "_bfa", value: "" },
        ]

        var getCookies = [];
        cookies.forEach((item) => {

            var g = chrome.cookies.get({
                url: "https://ctrip.com/",
                name: item.name
            });
            getCookies.push(g);
        })

        Promise.all(getCookies).then(values => {
            values.forEach((item, index) => {
                if (item)
                    cookies[index].value = item.value;
            })
            var cs = cookies.map(i => `${i.name}=${i.value}`).join("; ");
            resolve(cs)
        })
    });

}
/**
 * 携程官网
 * @returns 
 */
function getCookiesXC() {
    return new Promise((resolve, reject) => {
        var cookies = [

            { name: "UBT_VID", value: "" },
            { name: "GUID", value: "" },
            { name: "_RGUID", value: "" },
            { name: "MKT_CKID", value: "" },
            { name: "_ga", value: "" },
            { name: "nfes_isSupportWebP", value: "" },
            { name: "ibulocale", value: "" },
            { name: "cookiePricesDisplayed", value: "" },
            { name: "_abtest_userid", value: "" },
            { name: "cticket", value: "" },
            { name: "login_type", value: "" },
            { name: "login_uid", value: "" },
            { name: "DUID", value: "" },
            { name: "IsNonUser", value: "" },
            { name: "AHeadUserInfo", value: "" },
            { name: "_udl", value: "" },
            { name: "Session", value: "" },
            { name: "IBU_showtotalamt", value: "" },
            { name: "Hm_lvt_a8d6737197d542432f4ff4abc6e06384", value: "" },
            { name: "Union", value: "" },
            { name: "MKT_OrderClick", value: "" },
            { name: "MKT_Pagesource", value: "" },
            { name: "_ga_5DVRDQD429", value: "" },
            { name: "_ga_B77BES1Z8Z", value: "" },
            { name: "_ga_9BZF483VNQ", value: "" },
            { name: "ibulanguage", value: "" },
            { name: "_jzqco", value: "" },
            { name: "_bfa", value: "" },
        ]

        var getCookies = [];
        cookies.forEach((item) => {

            var g = chrome.cookies.get({
                url: "https://hotels.ctrip.com/",
                name: item.name
            });
            getCookies.push(g);
        })

        Promise.all(getCookies).then(values => {
            values.forEach((item, index) => {
                if (item)
                    cookies[index].value = item.value;
            })
            var cs = cookies.map(i => `${i.name}=${i.value}`).join("; ");
            resolve(cs)
        })
    });

}

async function sendFormData(url, formData) {
    try {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json', // 设置 Content-Type
                // 其他头部...
            },
            body: formData // 不需要设置Content-Type，浏览器会自动设置
        });
        if (!response.ok) {
            throw new Error(`HTTP错误! 状态码: ${response.status}`);
        }

        return await response.json();
    } catch (error) {
        console.error('表单提交失败:', error);
        throw error;
    }
}
$(() => {

    $("#test").click(() => {
        var data = chrome.cookies.get({
            url: "https://hotels.ctrip.com/",
            name: item.name
        })
        console.log(data);
    });
    $("#switchUserButton2").click(() => {

        getCookiesXC().then(cookie => {
            console.log(cookie);
            var url = "http://101.43.42.23:5000/XC/Login";
            //url = "http://localhost:5093/XC/Login";
            var data = "\"" + cookie.replace(/"/g, '\\"') + "\"";

            sendFormData(url, data).then(res => {
                console.log(res)
                $("#reslab").text(res)
            })

        })
    });
    $("#switchUserButton").click(() => {
        getCookies().then(cookie => {
            console.log(cookie);
            var url = "http://127.0.0.1:8081";
            var data = JSON.stringify({ data: cookie, type: 0 });

            sendFormData(url, data).then(res => {
                console.log(res)
                $("#reslab").text(res)





            })

        })

    })

})