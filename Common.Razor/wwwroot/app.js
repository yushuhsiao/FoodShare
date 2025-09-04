function AutoScroll(name) {
    var e = document.getElementById(name);
    e.scrollTop = e.scrollHeight;
}

var watchdog_count = 100;
var isWatchdogRunning = 0;

function clearWatchdog() {
    if (isWatchdogRunning == 0) {
        isWatchdogRunning = 1;
        var n = setInterval(function () {
            watchdog_count--;
            if (watchdog_count < 0) {
                watchdog_count = 10;
                var xhr = new XMLHttpRequest();
                xhr.open("GET", '/', false);
                xhr.send();
                if (xhr.status == 200)
                    location.reload();
            }
            //console.log(watchdog_count);
        }, 1000);
        //console.log(n);
    }
    watchdog_count = 100;
}

function Login(loginUrl, login_form) {

    // 創建一個新的 XMLHttpRequest 物件
    var xhr = new XMLHttpRequest();

    // 設定要發送的請求方法和 URL，將第三個參數設定為 false 表示同步請求
    xhr.open("POST", loginUrl, false);

    // 設定請求標頭，指定傳送 JSON 資料
    xhr.setRequestHeader("Content-Type", "application/json");

    // 將 JSON 資料轉換為字串
    var jsonString = JSON.stringify(login_form);

    // 發送同步請求，將 JSON 資料作為請求主體
    xhr.send(jsonString);

    // 在此處理伺服器回應，因為請求是同步的，所以不需要事件處理函式
    if (xhr.status === 200) {
        // 處理伺服器回應
        return JSON.parse(xhr.responseText);
    } else {
        // 請求失敗時的處理
        return { Success: false };
    }
}

function getWidth(id) {
    try {
        return document.getElementById(id).clientWidth;
    }
    catch { return 0; }
}

function getHeight(id) {
    try {
        return document.getElementById(id).clientHeight;
    }
    catch { return 0; }
}

function getTimeZone() {
    return Intl.DateTimeFormat().resolvedOptions().timeZone;
}
