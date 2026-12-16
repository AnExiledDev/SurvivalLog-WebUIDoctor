namespace WebUIDoctor.Core;

/// <summary>The scripts run in the Root page that reach into the CoreUI1 frame. They are kept here so the tests can run them.</summary>
public static class CoreUiScripts
{
    /// <summary>Finds the CoreUI1 frame from the Root page the way the trap list mod does.</summary>
    public const string FindFrame =
        "var fs=document.querySelectorAll('iframe'),w=null;" +
        "for(var i=0;i<fs.length;i++){var c=fs[i].contentWindow;if(!c)continue;" +
        "try{if(!/CoreUI1\\.html/i.test(String(c.location)))continue;}catch(e){continue;}w=c;break;}" +
        "if(!w)return 'no CoreUI1 frame';";

    /// <summary>
    /// Answers "ok|HH:MM|trap detail" with the page clock and what the page holds for its trap list. Since 1.2 the
    /// animal care panel uses the trap panel's classes too, so the trap panel is the .trap-panel whose label shows
    /// the page's trap header.
    /// </summary>
    public const string ReadClock =
        "(function(){try{" + FindFrame +
        "var s=w.eval('state');" +
        "var t=String(s.clockHour).padStart(2,'0')+':'+String(Math.floor(s.clockMinute/10)*10).padStart(2,'0');" +
        "var hd=String(s.i18n_trapHeader||'').trim(),ps=w.document.querySelectorAll('.trap-panel'),p=0;" +
        "for(var j=0;j<ps.length;j++){var l=ps[j].querySelector('.trap-toggle-label');if(l&&l.textContent.trim()===hd)p=1;}" +
        "var trap='active='+(s.trapsActive?1:0)+' traps='+(s.traps?s.traps.length:0)+' panel='+p;" +
        "return 'ok|'+t+'|'+trap;" +
        "}catch(e){return 'error: '+e;}})()";
}
