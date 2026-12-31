/**
 * 酒店服务平台
 * @returns 
 */
async function getCookies() {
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
    ];
    var res = [];

    for (let index = 0; index < cookies.length; index++) {
        const element = cookies[index];
        var g = await chrome.cookies.get({
            url: "https://ctrip.com/https://ctrip.com/",
            name: element.name
        });
        if (g) res.push(g);
    }
    return res;

}
/**
 * 携程官网
 * @returns 
 */
async function getCookiesXC() {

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
    var res = [];

    for (let index = 0; index < cookies.length; index++) {
        const element = cookies[index];

        var g = await chrome.cookies.get({
            url: "https://hotels.ctrip.com/",
            name: element.name
        });
        if (g) res.push(g);
    }

    return res;

}


async function sendFormData(url, formData) {
    try {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json', // 设置 Content-Type
                // 其他头部...
            },
            body: JSON.stringify(formData) // 不需要设置Content-Type，浏览器会自动设置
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

async function getCookiesIsExpired(url) {
    try {
        const response = await fetch(url, {
            method: 'GET',
            headers: {
                'Content-Type': 'application/json', // 设置 Content-Type
                // 其他头部...
            }
        });
        if (!response.ok) {
            $("#logSpan").text(`HTTP错误! 状态码: ${response.status}` + $("#logSpan").text())
        }
        return await response.json();
    } catch (error) {
        $("#logSpan").text(`获取cookie状态失败:${error}\r\n` + $("#logSpan").text())
        throw error;
    }
}
$(async () => {
    console.log(1)
    var baseUrl = "http://localhost:5093/";



    var ctripCookieTask = getCookiesIsExpired(baseUrl + "cookie/ctrip");
    var xiechengCookieTask = getCookiesIsExpired(baseUrl + "cookie/xiecheng");
    let ctripCookieReponse = undefined;
    let xiechengCookieReponse = undefined;

    const results = await Promise.allSettled([ctripCookieTask, xiechengCookieTask]);

    if (results.some(i => i.status == "rejected")) {
        $("#logSpan").text(`未连接桌面端，请先启动桌面程序\r\n` + $("#logSpan").text());
        return;
    }

    results.forEach((result, index) => {
        if (index == 0) {
            ctripCookieReponse = result.value;
            if (ctripCookieReponse.code == 1) {
                $("#ebookingLk").addClass("visible");
            } else if (ctripCookieReponse.code == 0) {
                $("#ebookingLk").removeClass("visible");
            }
        } else if (index == 1) {
            xiechengCookieReponse = result.value;
            if (xiechengCookieReponse.code == 1) {
                console.log(xiechengCookieReponse)
                $("#ctripLk").addClass("visible");
            } else if (xiechengCookieReponse.code == 0) {
                $("#ctripLk").removeClass("visible");
            }
        }
    });
    $("#switchUserButton").click(async () => {
        if (ctripCookieReponse.code == 1) {
            var cookieCtrip = await getCookies();
            console.log(cookieCtrip);
            var url = baseUrl + "cookie/ctrip";
            var response = await sendFormData(url, cookieCtrip);
            if (response.code == 0) {
                $("#ebookingLk").removeClass("visible");
            }
        }

        if (xiechengCookieReponse.code == 1) {
            var cookieXieCheng = await getCookiesXC();
            var url = baseUrl + "cookie/xiecheng";
            var response = await sendFormData(url, cookieXieCheng);
            if (response.code == 0) {
                $("#ctripLk").removeClass("visible");
            }
        }

        $("#logSpan").text(`发送完成\r\n` + $("#logSpan").text())
    })

    $("#deleteCookieButton").click(async () => {
        try {
            var response = await fetch(baseUrl + "cookie/xiecheng", { method: "DELETE" });
            $("#ebookingLk").addClass("visible");
            $("#ctripLk").addClass("visible");
            $("#logSpan").text((response.ok ? "已清空登陆凭证" : "清空失败") + `\r\n` + $("#logSpan").text());
        } catch (error) {
            $("#logSpan").text(`未连接桌面端，请先启动桌面程序\r\n` + $("#logSpan").text());
        }
    })

})