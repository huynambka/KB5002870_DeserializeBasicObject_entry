function LaunchBcs(publishedUrl, isCookieBasedAuthentication, installBcsMessage, installClrMessage, launchBcsError, cannotInstallNow, cannotRunFromInternetZone, dbupgradepending) {
    var boolClrInstalled = false;
    var boolBcsInstalled = false;
    var bcsLauncher = getLobiLauncher(installBcsMessage);
    if (bcsLauncher != null) {
        try {
            boolClrInstalled = bcsLauncher.CheckPrerequisites();

            if (boolClrInstalled == true) {
                try {
                    boolBcsInstalled = bcsLauncher.EnsureProductInstalled();
                }
                catch (ex) {
                    alert(installBcsMessage);
                }
                if (boolBcsInstalled == true) {
                    try {
                        bcsLauncher.SetCookieBasedAuthenticationFlag(isCookieBasedAuthentication);
                    }
                    catch (ex) {
                        //for beta2 O14, we don't have this method in our ActiveX object.
                    }
                    try {
                        bcsLauncher.LaunchPackage(publishedUrl);
                    }
                    catch (ex) {
                        //solution in pending state
                        if (ex.number == -2147220990) {
                            alert(cannotInstallNow);
                        }
                        //db upgrade pending
                        else if (ex.number == -2147220989) {
                            alert(dbupgradepending);
                        }
                        else {
                            alert(launchBcsError);
                        }
                    }
                }
                else {
                    alert(installBcsMessage);
                }
            }
            else {
                alert(installClrMessage);
            }
        }
        catch (ex) {
            if (ex.number == -2146828218) {
                alert(cannotRunFromInternetZone);
            }
            else {
                alert(installClrMessage);
            }
        }
    }
}

function getLobiLauncher(installBcsMessage) {
    var bcsLauncher = null;
    var bcsLauncherNames = ['BCSLaunch.Launcher.3', 'BCSLaunch.Launcher.2', 'BCSLaunch.Launcher.1'];
    for (var i = 0; i < bcsLauncherNames.length; i++) {
        var s = bcsLauncherNames[i];
        try {
            bcsLauncher = new ActiveXObject(s);
            break;
        }
        catch (ex) {
            continue;
        }
    }
    
    if (bcsLauncher == 'undefined' || bcsLauncher == null) {
        alert(installBcsMessage);
    }

    return bcsLauncher;
}
