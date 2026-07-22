function __setActivePage(pageHref) {
    let elem = `a[href="${pageHref}"]`;
    let foo = document.querySelector(elem);
    foo.classList.add('active')
}
function __showLoadingMask() {
    $('.loading-mask').css('display', 'flex');
}
function __hideLoadingMask() {
    setTimeout(function () {
        $('.loading-mask').hide();
    }, 350);
}
function __setCookie(cname, cvalue, exdays) {
    const d = new Date();
    d.setTime(d.getTime() + (exdays * 24 * 60 * 60 * 1000));
    let expires = "expires=" + d.toUTCString();
    document.cookie = cname + "=" + cvalue + ";" + expires + ";path=/";
}

function __getCookie(name) {
    let cookieName = name + '=';
    let cookies = document.cookie.split(';');
    for (let cookie of cookies) {
        cookie = cookie.trim();
        if (cookie.indexOf(cookieName) === 0) {
            return cookie.substring(cookieName.length);
        }
    }
    return null;
}