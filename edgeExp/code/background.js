//插件不再连接服务端，改为轮询桌面端本地服务，把凭证失效数量显示在角标上
var baseUrl = "http://localhost:5093/";

async function refreshBadge() {
    try {
        const results = await Promise.all([
            fetch(baseUrl + "cookie/ctrip").then(r => r.json()),
            fetch(baseUrl + "cookie/xiecheng").then(r => r.json())
        ]);
        //code == 1 表示凭证已失效，需要重新发送登录凭证
        const expiredCount = results.filter(i => i && i.code == 1).length;
        chrome.action.setBadgeBackgroundColor({ color: "#FF0000" });
        chrome.action.setBadgeText({
            text: expiredCount == 0 ? "" : String(expiredCount)
        });
    } catch (error) {
        //桌面端未启动
        chrome.action.setBadgeText({ text: "" });
        console.warn("获取凭证状态失败，请先启动桌面程序:", error);
    }
}

chrome.alarms.create("cookieStatus", { periodInMinutes: 1 });
chrome.alarms.onAlarm.addListener((alarm) => {
    if (alarm.name === "cookieStatus") refreshBadge();
});
chrome.runtime.onInstalled.addListener(refreshBadge);
chrome.runtime.onStartup.addListener(refreshBadge);

refreshBadge();
