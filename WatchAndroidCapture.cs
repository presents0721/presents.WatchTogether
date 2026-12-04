using System;
using System.IO;
using System.Threading;
#if ANDROID
using Alife.Foundation;
#endif

namespace presents.WatchTogether;

/// <summary>
/// Android 端画面抓取：screencap -p 全屏 PNG → JPEG byte[]。
/// 只在 Android 热编译时参与；PC 端是空实现，不被调用。
/// </summary>
public static class WatchAndroidCapture
{
#if ANDROID
    public static byte[]? CaptureJpeg()
    {
        try
        {
            string tmp = Path.Combine(AlifePath.TempFolderPath, "watch_shot_" + Guid.NewGuid().ToString("N") + ".png");
            // screencap 偶发卡住（相机/投影占用时），绝不无超时同步等待——
            // 否则 Timer 线程的 ticking 永不归零，整个陪看模块停摆。
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var shell = Alife.Client.Android.AndroidAlifePlatform.ExecuteShellAsync(
                "screencap -p '" + tmp.Replace("'", "'\"'\"'") + "' 2>&1", cts.Token).GetAwaiter().GetResult();
            if (shell.ExitCode != 0 || !File.Exists(tmp)) return null;

            byte[] jpeg;
            using (var bmp = Android.Graphics.BitmapFactory.DecodeFile(tmp))
            {
                if (bmp == null) { try { File.Delete(tmp); } catch { } return null; }
                using var ms = new MemoryStream();
                bmp.Compress(Android.Graphics.Bitmap.CompressFormat.Jpeg!, 82, ms);
                jpeg = ms.ToArray();
            }
            try { File.Delete(tmp); } catch { }
            return jpeg;
        }
        catch { return null; }
    }
#else
    public static byte[]? CaptureJpeg() => null;
#endif
}
