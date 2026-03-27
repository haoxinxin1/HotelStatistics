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

            { name: "UBT_VID",value:""},
            { name: "GUID",value:""},
            { name: "_RGUID",value:""},
            { name: "MKT_CKID",value:""},
            { name: "_ga",value:""},
            { name: "nfes_isSupportWebP",value:""},
            { name: "ibulocale",value:""},
            { name: "cookiePricesDisplayed",value:""},
            { name: "_abtest_userid",value:""},
            { name: "cticket",value:""},
            { name: "login_type",value:""},
            { name: "login_uid",value:""},
            { name: "DUID",value:""},
            { name: "IsNonUser",value:""},
            { name: "AHeadUserInfo",value:""},
            { name: "_udl",value:""},
            { name: "Session",value:""},
            { name: "IBU_showtotalamt",value:""},
            { name: "Hm_lvt_a8d6737197d542432f4ff4abc6e06384",value:""},
            { name: "Union",value:""},
            { name: "MKT_OrderClick",value:""},
            { name: "MKT_Pagesource",value:""},
            { name: "_ga_5DVRDQD429",value:""},
            { name: "_ga_B77BES1Z8Z",value:""},
            { name: "_ga_9BZF483VNQ",value:""},
            { name: "ibulanguage",value:""},
            { name: "_jzqco",value:""},
            { name: "_bfa",value:""},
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

function ajax(url, cookie, queryJson) {
    return new Promise((resolve, reject) => {
        $.ajax({
            data: JSON.stringify(queryJson),
            url: url, // 请求的 URL
            type: "POST", // 请求类型 (GET 或 POST)

            contentType: "application/json;charset=UTF-8", // 设置内容类型为 JSON
            success: function (response) {
                console.log(response)
                if (!response || !response.code || response.code != 200) {
                    alert("请求错误");
                    return;
                }
                resolve(response.data)
            },
            error: function (xhr, status, error) {
                reject(`请求失败:${error}`);
            }
        });
    });
}
$(() => {
    console.log(1111)
    $("#switchUserButton").click(() => {
        async function sendFormData(url, formData) {
            try {
                const response = await fetch(url, {
                    method: 'POST',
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
        getCookies().then(cookie => {
            console.log(cookie);
            var url = "http://127.0.0.1:8081";
            var data = JSON.stringify({ data: cookie,type:0 });

            sendFormData(url, data).then(res => {
                console.log(res)
                $("#reslab").text(res)

                
                getCookiesXC().then(cookie => {
                    console.log(cookie);
                    var url = "http://127.0.0.1:8081";
                    var data = JSON.stringify({ data: cookie,type:1});

                    sendFormData(url, data).then(res => {
                        console.log(res)
                        $("#reslab").text(res)




                    })

                })


            })

        })

    })

})