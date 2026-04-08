importScripts('signalr.min.js');
var baseUlr = "http://localhost:5093/";
//baseUlr = "http://101.43.42.23:5001/";
var conId = "1";

const connection = new signalR.HubConnectionBuilder()
    .withUrl(baseUlr + "notificationLoginHub")
    .withAutomaticReconnect() // .NET 8 支持自动重连策略
    .build();

connection.onreconnected((connectionId) => {
    conId = connectionId;
    heartbeat(connectionId);
    console.log("重连成功，新连接ID:", connectionId);
});
var heartbeat = async (conIds) => {
    try {
        await connection.invoke('Ping', conIds);
    } catch (error) {
        console.warn('心跳失败:', error);
    }
}
connection.onreconnecting((error) => {
    console.log("连接断开，正在尝试重连...", error);
});

console.log(connection)
connection.onclose(() => {
    conId = null;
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
connection.on("Ping", (c) => {
    console.log(c)
});

setInterval(async () => {
    if (conId)
        await heartbeat(conId);
}, 30000); // 每30秒一次
connection.start();