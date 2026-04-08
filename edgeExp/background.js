importScripts('signalr.min.js');
var baseUlr = "http://localhost:5093/";
baseUlr = "http://101.43.42.23:5001/";
const connection = new signalR.HubConnectionBuilder()
    .withUrl(baseUlr + "notificationLoginHub")
    .withAutomaticReconnect() // .NET 8 支持自动重连策略
    .build();
connection.onreconnecting((error) => {
    console.log("连接断开，正在尝试重连...", error);
});
connection.onreconnected((connectionId) => {
    console.log("重连成功，新连接ID:", connectionId);
});
connection.onclose(() => {
    console.log("连接已关闭。");
});
connection.on("ReceiveMessageIsExpiredCount", (c) => {
    chrome.action.setBadgeText({
        text: String("...")
    });

    setTimeout(() => {
        chrome.action.setBadgeText({
            text: c == 0 ? null : String(c)
        });
    }, 3000);
});
connection.start();