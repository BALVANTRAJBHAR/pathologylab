using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
//using Microsoft.Office.Interop.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;

using PdfFont = iTextSharp.text.Font;
using PdfRectangle = iTextSharp.text.Rectangle;

using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
//using ExcelApp = Microsoft.Office.Interop.Excel.Application;

public static class Module1
{
    public static string ACCDBLOC = "";
    public static string ExcelFileName = ""; 
    public static Microsoft.Office.Interop.Excel.Application EXCELAPP = new Microsoft.Office.Interop.Excel.Application();
    //public static Workbook WORKBOOK = null;
    public static string SHEETNAME = "";
    public static string IMPEXCPATH = "";
    public static string USERS = "";
    public static string TEMPERATURE = "";
    public static string LOCATION = "";

    private static readonly HttpClient httpClient = new HttpClient();

    private const string DriveReportsFolderName = "PATHOLOGY_REPORTS";
    private const string DriveOAuthTokenFileName = "drive_oauth_token.json";

    private static void AppendDriveQrLog(string outputPdfPath, string message)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(outputPdfPath))
                return;

            string logPath = Path.Combine(Path.GetDirectoryName(outputPdfPath), Path.GetFileNameWithoutExtension(outputPdfPath) + ".driveqr.log");
            File.AppendAllText(logPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + message + Environment.NewLine);
        }

        catch
        {
        }
    }

    private static string CreateDriveHeaderPdfCopy(string sourcePdfPath)
    {
        if (string.IsNullOrWhiteSpace(sourcePdfPath) || !File.Exists(sourcePdfPath))
            return "";

        string tempPath = Path.Combine(Path.GetDirectoryName(sourcePdfPath), Path.GetFileNameWithoutExtension(sourcePdfPath) + "_drive" + Path.GetExtension(sourcePdfPath));

        try
        {
            using (var reader = new PdfReader(sourcePdfPath))
            using (var fsOut = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var stamper = new PdfStamper(reader, fsOut))
            {
                PdfContentByte cb = stamper.GetOverContent(1);
                BaseFont bf = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);

                var pageSize = reader.GetPageSize(1);
                float pageW = pageSize.Width;
                float pageH = pageSize.Height;

                float x = pageW * 0.5f;
                float y1 = pageH - 55f;
                float y2 = pageH - 70f;

                cb.BeginText();
                cb.SetFontAndSize(bf, 12f);
                cb.ShowTextAligned(Element.ALIGN_CENTER, "S K PATHOLOGY", x, y1, 0);
                cb.SetFontAndSize(bf, 10f);
                cb.ShowTextAligned(Element.ALIGN_CENTER, "MAUDHA, GHAZIPUR", x, y2, 0);
                cb.EndText();
            }

            return tempPath;
        }
        catch
        {
            try
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
            catch
            {
            }
            return "";
        }
    }

    private static string GetDriveOAuthTokenPath()
    {
        try
        {
            string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pathology");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, DriveOAuthTokenFileName);
        }
        catch
        {
            return Path.Combine(Application.StartupPath, DriveOAuthTokenFileName);
        }
    }

    private static string GetJsonStringValueLooseUnescaped(string json, string key)
    {
        string val = GetJsonStringValueLoose(json, key);
        if (string.IsNullOrEmpty(val))
            return "";

        try
        {
            return val.Replace("\\/", "/");
        }
        catch
        {
            return val;
        }
    }

    private static string ExtractOAuthClientId(string json)
    {
        string v = GetJsonStringValueLooseUnescaped(json, "client_id");
        if (!string.IsNullOrWhiteSpace(v))
            return v;

        int webIdx = json.IndexOf("\"web\"", StringComparison.OrdinalIgnoreCase);
        if (webIdx >= 0)
            return GetJsonStringValueLooseUnescaped(json.Substring(webIdx), "client_id");

        int instIdx = json.IndexOf("\"installed\"", StringComparison.OrdinalIgnoreCase);
        if (instIdx >= 0)
            return GetJsonStringValueLooseUnescaped(json.Substring(instIdx), "client_id");

        return "";
    }

    private static string ExtractOAuthClientSecret(string json)
    {
        string v = GetJsonStringValueLooseUnescaped(json, "client_secret");
        if (!string.IsNullOrWhiteSpace(v))
            return v;

        int webIdx = json.IndexOf("\"web\"", StringComparison.OrdinalIgnoreCase);
        if (webIdx >= 0)
            return GetJsonStringValueLooseUnescaped(json.Substring(webIdx), "client_secret");

        int instIdx = json.IndexOf("\"installed\"", StringComparison.OrdinalIgnoreCase);
        if (instIdx >= 0)
            return GetJsonStringValueLooseUnescaped(json.Substring(instIdx), "client_secret");

        return "";
    }

    private static bool LooksLikeServiceAccountJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;
        return json.IndexOf("\"private_key\"", StringComparison.OrdinalIgnoreCase) >= 0 &&
               json.IndexOf("\"client_email\"", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool LooksLikeOAuthClientJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return false;
        return json.IndexOf("\"client_id\"", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static string BuildAuthUrl(string clientId, string redirectUri)
    {
        string scope = Uri.EscapeDataString("https://www.googleapis.com/auth/drive.file");
        return "https://accounts.google.com/o/oauth2/v2/auth" +
               "?response_type=code" +
               "&client_id=" + Uri.EscapeDataString(clientId) +
               "&redirect_uri=" + Uri.EscapeDataString(redirectUri) +
               "&scope=" + scope +
               "&access_type=offline" +
               "&prompt=consent";
    }

    private static string ReadHttpListenerCode(HttpListener listener)
    {
        HttpListenerContext ctx = listener.GetContext();
        string qs = ctx.Request.Url.Query;
        string code = "";
        if (!string.IsNullOrWhiteSpace(qs))
        {
            int idx = qs.IndexOf("code=", StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                idx += 5;
                int end = qs.IndexOf('&', idx);
                string token = end < 0 ? qs.Substring(idx) : qs.Substring(idx, end - idx);
                code = Uri.UnescapeDataString(token);
            }
        }

        byte[] ok = Encoding.UTF8.GetBytes("<html><body><h3>Login successful. You can close this window.</h3></body></html>");
        ctx.Response.StatusCode = 200;
        ctx.Response.ContentType = "text/html";
        ctx.Response.OutputStream.Write(ok, 0, ok.Length);
        try { ctx.Response.OutputStream.Close(); } catch { }
        return code;
    }

    private static string CreateTokenJson(string accessToken, long expiresAtUnix, string refreshToken)
    {
        string at = accessToken?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
        string rt = refreshToken?.Replace("\\", "\\\\").Replace("\"", "\\\"") ?? "";
        return "{" +
               "\"access_token\":\"" + at + "\"," +
               "\"expires_at\":" + expiresAtUnix.ToString(CultureInfo.InvariantCulture) + "," +
               "\"refresh_token\":\"" + rt + "\"" +
               "}";
    }

    private class DriveUploadResult
    {
        public string FileId;
        public string WebViewLink;
    }

    private static string GetOAuthAccessTokenInteractive(string oauthClientJsonPath, string logPdfPath)
    {
        string clientJson = File.ReadAllText(oauthClientJsonPath);
        string clientId = ExtractOAuthClientId(clientJson);
        string clientSecret = ExtractOAuthClientSecret(clientJson);
        if (string.IsNullOrWhiteSpace(clientId))
        {
            AppendDriveQrLog(logPdfPath, "OAuth client_id missing in: " + oauthClientJsonPath);
            return "";
        }

        string redirectUri = "http://127.0.0.1:53682/";

        using (var listener = new HttpListener())
        {
            listener.Prefixes.Add(redirectUri);
            listener.Start();

            string authUrl = BuildAuthUrl(clientId, redirectUri);
            AppendDriveQrLog(logPdfPath, "OAuth starting. Opening browser...");
            try { Process.Start(authUrl); } catch { }

            string code = ReadHttpListenerCode(listener);
            listener.Stop();

            if (string.IsNullOrWhiteSpace(code))
            {
                AppendDriveQrLog(logPdfPath, "OAuth failed: empty code.");
                return "";
            }

            string tokenUrl = "https://oauth2.googleapis.com/token";
            var dict = new Dictionary<string, string>
            {
                { "code", code },
                { "client_id", clientId },
                { "redirect_uri", redirectUri },
                { "grant_type", "authorization_code" }
            };
            if (!string.IsNullOrWhiteSpace(clientSecret))
                dict["client_secret"] = clientSecret;

            HttpResponseMessage resp = httpClient.PostAsync(tokenUrl, new FormUrlEncodedContent(dict)).GetAwaiter().GetResult();
            string respJson = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode)
            {
                AppendDriveQrLog(logPdfPath, "OAuth token exchange failed HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase);
                AppendDriveQrLog(logPdfPath, "OAuth token response: " + respJson);
                return "";
            }

            string accessToken = GetJsonStringValueLoose(respJson, "access_token");
            string refreshToken = GetJsonStringValueLoose(respJson, "refresh_token");
            string expiresInStr = GetJsonStringValueLoose(respJson, "expires_in");
            long expiresIn = 3600;
            long.TryParse(expiresInStr, out expiresIn);
            long expiresAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + Math.Max(60, expiresIn - 30);

            if (string.IsNullOrWhiteSpace(accessToken))
            {
                AppendDriveQrLog(logPdfPath, "OAuth token exchange OK but access_token empty. Response: " + respJson);
                return "";
            }

            try
            {
                string tokenPath = GetDriveOAuthTokenPath();
                File.WriteAllText(tokenPath, CreateTokenJson(accessToken, expiresAt, refreshToken));
                AppendDriveQrLog(logPdfPath, "OAuth token saved: " + tokenPath);
            }
            catch
            {
            }

            return accessToken;
        }
    }

    private static string GetOAuthAccessTokenFromCacheOrRefresh(string oauthClientJsonPath, string logPdfPath)
    {
        string tokenPath = GetDriveOAuthTokenPath();
        string tokenJson = "";
        try { if (File.Exists(tokenPath)) tokenJson = File.ReadAllText(tokenPath); } catch { }

        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        string cachedAccess = GetJsonStringValueLoose(tokenJson, "access_token");
        string expiresAtStr = GetJsonStringValueLoose(tokenJson, "expires_at");
        string refreshToken = GetJsonStringValueLoose(tokenJson, "refresh_token");
        long expiresAt = 0;
        long.TryParse(expiresAtStr, out expiresAt);

        if (!string.IsNullOrWhiteSpace(cachedAccess) && expiresAt > now + 60)
            return cachedAccess;

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            try
            {
                string clientJson = File.ReadAllText(oauthClientJsonPath);
                string clientId = ExtractOAuthClientId(clientJson);
                string clientSecret = ExtractOAuthClientSecret(clientJson);
                if (!string.IsNullOrWhiteSpace(clientId))
                {
                    var dict = new Dictionary<string, string>
                    {
                        { "client_id", clientId },
                        { "grant_type", "refresh_token" },
                        { "refresh_token", refreshToken }
                    };
                    if (!string.IsNullOrWhiteSpace(clientSecret))
                        dict["client_secret"] = clientSecret;

                    HttpResponseMessage resp = httpClient.PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(dict)).GetAwaiter().GetResult();
                    string respJson = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    if (resp.IsSuccessStatusCode)
                    {
                        string newAccess = GetJsonStringValueLoose(respJson, "access_token");
                        string expiresInStr = GetJsonStringValueLoose(respJson, "expires_in");
                        long expiresIn = 3600;
                        long.TryParse(expiresInStr, out expiresIn);
                        long newExpiresAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + Math.Max(60, expiresIn - 30);
                        if (!string.IsNullOrWhiteSpace(newAccess))
                        {
                            try { File.WriteAllText(tokenPath, CreateTokenJson(newAccess, newExpiresAt, refreshToken)); } catch { }
                            return newAccess;
                        }
                    }
                    else
                    {
                        AppendDriveQrLog(logPdfPath, "OAuth refresh failed HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase);
                        AppendDriveQrLog(logPdfPath, "OAuth refresh response: " + respJson);
                    }
                }
            }
            catch
            {
            }
        }

        return GetOAuthAccessTokenInteractive(oauthClientJsonPath, logPdfPath);
    }

    public static string GetPreferredDriveCredentialsPath()
    {
        string oauthClient = Path.Combine(Application.StartupPath, "drive_oauth_client.json");
        if (File.Exists(oauthClient))
            return oauthClient;

        string svc = Path.Combine(Application.StartupPath, "pathology-report-system-7d0d3fb08c76.json");
        if (File.Exists(svc))
            return svc;

        return "";
    }

    private static bool UpdateDriveFileContent(string pdfPath, string accessToken, string fileId)
    {
        if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath))
            return false;
        if (string.IsNullOrWhiteSpace(accessToken) || string.IsNullOrWhiteSpace(fileId))
            return false;

        try
        {
            string updateUrl = "https://www.googleapis.com/upload/drive/v3/files/" + Uri.EscapeDataString(fileId) + "?uploadType=media";
            using (var req = new HttpRequestMessage(new HttpMethod("PATCH"), updateUrl))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                req.Content = new ByteArrayContent(File.ReadAllBytes(pdfPath));
                req.Content.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

                HttpResponseMessage resp = httpClient.SendAsync(req).GetAwaiter().GetResult();
                string json = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (!resp.IsSuccessStatusCode)
                {
                    AppendDriveQrLog(pdfPath, "Drive update failed HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase);
                    AppendDriveQrLog(pdfPath, "Drive update response: " + json);
                    return false;
                }

                AppendDriveQrLog(pdfPath, "Drive file content updated (QR included). fileId=" + fileId);
                return true;
            }
        }
        catch (Exception ex)
        {
            AppendDriveQrLog(pdfPath, "Drive update exception: " + ex.Message);
            return false;
        }
    }

    private static DriveUploadResult UploadPdfToDriveAndMakePublicWithAccessToken(string pdfPath, string accessToken)
    {
        if (string.IsNullOrWhiteSpace(accessToken))
            return null;

        string folderId = DriveFindFolderId(accessToken, DriveReportsFolderName);
        if (string.IsNullOrWhiteSpace(folderId))
            folderId = DriveCreateFolder(accessToken, DriveReportsFolderName);

        string fileName = Path.GetFileName(pdfPath);
        string meta = "{\"name\":\"" + fileName.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"" +
            (string.IsNullOrWhiteSpace(folderId) ? "" : ",\"parents\":[\"" + folderId.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"]") +
            "}";

        string boundary = "----PathologyBoundary" + DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture);
        byte[] fileBytes = File.ReadAllBytes(pdfPath);

        using (var ms = new MemoryStream())
        {
            Action<string> writeStr = s =>
            {
                byte[] b = Encoding.UTF8.GetBytes(s);
                ms.Write(b, 0, b.Length);
            };

            writeStr("--" + boundary + "\r\n");
            writeStr("Content-Type: application/json; charset=UTF-8\r\n\r\n");
            writeStr(meta + "\r\n");

            writeStr("--" + boundary + "\r\n");
            writeStr("Content-Type: application/pdf\r\n\r\n");
            ms.Write(fileBytes, 0, fileBytes.Length);
            writeStr("\r\n");

            writeStr("--" + boundary + "--\r\n");

            string uploadUrl = "https://www.googleapis.com/upload/drive/v3/files?uploadType=multipart&fields=id,webViewLink";
            using (var req = new HttpRequestMessage(HttpMethod.Post, uploadUrl))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                req.Content = new ByteArrayContent(ms.ToArray());
                req.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/related; boundary=" + boundary);

                HttpResponseMessage resp = httpClient.SendAsync(req).GetAwaiter().GetResult();
                string respJson = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (!resp.IsSuccessStatusCode)
                {
                    AppendDriveQrLog(pdfPath, "Upload (OAuth) failed HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase);
                    AppendDriveQrLog(pdfPath, "Upload (OAuth) response: " + respJson);
                    return null;
                }

                string fileId = GetJsonStringValueLoose(respJson, "id");
                string webViewLink = GetJsonStringValueLoose(respJson, "webViewLink");
                if (string.IsNullOrWhiteSpace(fileId))
                {
                    AppendDriveQrLog(pdfPath, "Upload (OAuth) OK but fileId parse failed. Response: " + respJson);
                    return null;
                }

                try
                {
                    string permUrl = "https://www.googleapis.com/drive/v3/files/" + Uri.EscapeDataString(fileId) + "/permissions";
                    string permBody = "{\"type\":\"anyone\",\"role\":\"reader\"}";
                    using (var permReq = new HttpRequestMessage(HttpMethod.Post, permUrl))
                    {
                        permReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                        permReq.Content = new StringContent(permBody, Encoding.UTF8, "application/json");
                        HttpResponseMessage permResp = httpClient.SendAsync(permReq).GetAwaiter().GetResult();
                        string permJson = permResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        if (!permResp.IsSuccessStatusCode)
                        {
                            AppendDriveQrLog(pdfPath, "Permission (OAuth) failed HTTP " + (int)permResp.StatusCode + " " + permResp.ReasonPhrase);
                            AppendDriveQrLog(pdfPath, "Permission (OAuth) response: " + permJson);
                        }
                    }
                }
                catch
                {
                }

                var result = new DriveUploadResult();
                result.FileId = fileId;
                result.WebViewLink = webViewLink;
                if (string.IsNullOrWhiteSpace(result.WebViewLink))
                {
                    result.WebViewLink = "https://drive.google.com/file/d/" + fileId + "/view?usp=sharing";
                    AppendDriveQrLog(pdfPath, "Fallback link (OAuth) used: " + result.WebViewLink);
                }
                return result;
            }
        }
    }

    public static async Task UpdateLocationAndTemperatureAsync()
    {
        try
        {
            httpClient.Timeout = TimeSpan.FromSeconds(10);

            try
            {
                if (!httpClient.DefaultRequestHeaders.UserAgent.Any())
                    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("PathologyApp/1.0");
            }
            catch
            {
            }

            (double lat1, double lon1) = await GetLatLonFromIpApiAsync().ConfigureAwait(false);
            (double lat2, double lon2) = await GetLatLonFromIpApiCoAsync().ConfigureAwait(false);

            string loc1 = await ReverseGeocodeToDistrictLocationAsync(lat1, lon1).ConfigureAwait(false);
            string loc2 = await ReverseGeocodeToDistrictLocationAsync(lat2, lon2).ConfigureAwait(false);

            if (string.IsNullOrWhiteSpace(loc1))
                loc1 = await GetLocationFromIpApiAsync().ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(loc2))
                loc2 = await GetLocationFromIpApiCoAsync().ConfigureAwait(false);

            string selectedLoc = SelectBestLocation(loc1, loc2);
            if (!string.IsNullOrWhiteSpace(selectedLoc))
                LOCATION = selectedLoc;

            (double lat, double lon) = SelectBestLatLon(lat1, lon1, lat2, lon2, selectedLoc == loc2);
            if (double.IsNaN(lat) || double.IsNaN(lon) || double.IsInfinity(lat) || double.IsInfinity(lon))
                return;

            string meteoUrl = "https://api.open-meteo.com/v1/forecast?latitude=" + lat.ToString(CultureInfo.InvariantCulture) +
                              "&longitude=" + lon.ToString(CultureInfo.InvariantCulture) +
                              "&current=temperature_2m";
            string meteoJson = await httpClient.GetStringAsync(meteoUrl).ConfigureAwait(false);

            string currentObjJson = GetJsonObjectJson(meteoJson, "current");
            double tempC = GetJsonDoubleValue(currentObjJson, "temperature_2m");
            if (double.IsNaN(tempC))
                tempC = GetTemperatureFromCurrentScope(meteoJson);
            if (!double.IsNaN(tempC) && !double.IsInfinity(tempC))
                TEMPERATURE = tempC.ToString("0.0", CultureInfo.InvariantCulture) + " °C";
        }
        catch
        {
        }
    }

    private static string GetJsonStringValueLoose(string json, string key)
    {
        if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key))
            return "";

        string needle = "\"" + key + "\":";
        int idx = json.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return "";
        idx += needle.Length;

        while (idx < json.Length && char.IsWhiteSpace(json[idx])) idx++;
        if (idx >= json.Length)
            return "";

        if (json[idx] == '"')
        {
            idx++;
            int end = idx;
            while (end < json.Length)
            {
                if (json[end] == '"' && json[end - 1] != '\\')
                    break;
                end++;
            }
            if (end >= json.Length)
                return "";
            string raw = json.Substring(idx, end - idx);
            return raw.Replace("\\n", "\n").Replace("\\r", "\r").Replace("\\t", "\t");
        }

        int endNonQuoted = idx;
        while (endNonQuoted < json.Length && json[endNonQuoted] != ',' && json[endNonQuoted] != '}' && !char.IsWhiteSpace(json[endNonQuoted]))
            endNonQuoted++;
        return json.Substring(idx, endNonQuoted - idx).Trim();
    }

    private static string Base64UrlEncode(byte[] data)
    {
        return Convert.ToBase64String(data)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static RsaPrivateCrtKeyParameters ReadRsaPrivateKeyFromPem(string pem)
    {
        if (string.IsNullOrWhiteSpace(pem))
            return null;

        using (var sr = new StringReader(pem))
        {
            var pr = new PemReader(sr);
            object obj = pr.ReadObject();

            if (obj is AsymmetricCipherKeyPair kp)
                return kp.Private as RsaPrivateCrtKeyParameters;

            return obj as RsaPrivateCrtKeyParameters;
        }
    }

    private static string CreateJwtAssertion(string clientEmail, string tokenUri, string scope, string privateKeyPem)
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        long exp = now + 3600;

        string headerJson = "{\"alg\":\"RS256\",\"typ\":\"JWT\"}";
        string payloadJson = "{" +
            "\"iss\":\"" + clientEmail.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"," +
            "\"scope\":\"" + scope.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"," +
            "\"aud\":\"" + tokenUri.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"," +
            "\"exp\":" + exp.ToString(CultureInfo.InvariantCulture) + "," +
            "\"iat\":" + now.ToString(CultureInfo.InvariantCulture) +
            "}";

        string headerB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(headerJson));
        string payloadB64 = Base64UrlEncode(Encoding.UTF8.GetBytes(payloadJson));
        string signingInput = headerB64 + "." + payloadB64;

        RsaPrivateCrtKeyParameters privateKey = ReadRsaPrivateKeyFromPem(privateKeyPem);
        if (privateKey == null)
            return "";

        ISigner signer = SignerUtilities.GetSigner("SHA-256withRSA");
        signer.Init(true, privateKey);
        byte[] inputBytes = Encoding.UTF8.GetBytes(signingInput);
        signer.BlockUpdate(inputBytes, 0, inputBytes.Length);
        byte[] sig = signer.GenerateSignature();

        return signingInput + "." + Base64UrlEncode(sig);
    }

    private static string GetServiceAccountAccessToken(string serviceAccountJsonPath)
    {
        string json = File.ReadAllText(serviceAccountJsonPath);

        string clientEmail = GetJsonStringValueLoose(json, "client_email");
        string privateKey = GetJsonStringValueLoose(json, "private_key");
        string tokenUri = GetJsonStringValueLoose(json, "token_uri");

        if (string.IsNullOrWhiteSpace(clientEmail) || string.IsNullOrWhiteSpace(privateKey) || string.IsNullOrWhiteSpace(tokenUri))
            return "";

        string assertion = CreateJwtAssertion(clientEmail, tokenUri, "https://www.googleapis.com/auth/drive", privateKey);
        if (string.IsNullOrWhiteSpace(assertion))
            return "";

        using (var req = new HttpRequestMessage(HttpMethod.Post, tokenUri))
        {
            req.Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "urn:ietf:params:oauth:grant-type:jwt-bearer" },
                { "assertion", assertion }
            });

            HttpResponseMessage resp = httpClient.SendAsync(req).GetAwaiter().GetResult();
            string respJson = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode)
                return "";

            return GetJsonStringValueLoose(respJson, "access_token");
        }
    }

    private static string DriveFindFolderId(string accessToken, string folderName)
    {
        string q = "mimeType='application/vnd.google-apps.folder' and name='" + folderName.Replace("'", "\\'") + "' and trashed=false";
        string url = "https://www.googleapis.com/drive/v3/files?q=" + Uri.EscapeDataString(q) + "&fields=files(id,name)";

        using (var req = new HttpRequestMessage(HttpMethod.Get, url))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            HttpResponseMessage resp = httpClient.SendAsync(req).GetAwaiter().GetResult();
            string json = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode)
                return "";

            int idIdx = json.IndexOf("\"id\"", StringComparison.OrdinalIgnoreCase);
            if (idIdx < 0)
                return "";
            return GetJsonStringValueLoose(json.Substring(idIdx), "id");
        }
    }

    private static string DriveCreateFolder(string accessToken, string folderName)
    {
        string url = "https://www.googleapis.com/drive/v3/files?fields=id";
        string body = "{\"name\":\"" + folderName.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\",\"mimeType\":\"application/vnd.google-apps.folder\"}";

        using (var req = new HttpRequestMessage(HttpMethod.Post, url))
        {
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            req.Content = new StringContent(body, Encoding.UTF8, "application/json");
            HttpResponseMessage resp = httpClient.SendAsync(req).GetAwaiter().GetResult();
            string json = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
            if (!resp.IsSuccessStatusCode)
                return "";
            return GetJsonStringValueLoose(json, "id");
        }
    }

    private static DriveUploadResult UploadPdfToDriveAndMakePublic(string pdfPath, string serviceAccountJsonPath)
    {
        if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath))
            return null;
        if (string.IsNullOrWhiteSpace(serviceAccountJsonPath) || !File.Exists(serviceAccountJsonPath))
            return null;

        string accessToken = GetServiceAccountAccessToken(serviceAccountJsonPath);
        if (string.IsNullOrWhiteSpace(accessToken))
        {
            AppendDriveQrLog(pdfPath, "Access token failed (empty). Check service account JSON + system clock.");
            return null;
        }

        string folderId = DriveFindFolderId(accessToken, DriveReportsFolderName);
        if (string.IsNullOrWhiteSpace(folderId))
            folderId = DriveCreateFolder(accessToken, DriveReportsFolderName);

        string fileName = Path.GetFileName(pdfPath);
        string meta = "{\"name\":\"" + fileName.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"" +
            (string.IsNullOrWhiteSpace(folderId) ? "" : ",\"parents\":[\"" + folderId.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"]") +
            "}";

        string boundary = "----PathologyBoundary" + DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture);
        byte[] fileBytes = File.ReadAllBytes(pdfPath);

        using (var ms = new MemoryStream())
        {
            Action<string> writeStr = s =>
            {
                byte[] b = Encoding.UTF8.GetBytes(s);
                ms.Write(b, 0, b.Length);
            };

            writeStr("--" + boundary + "\r\n");
            writeStr("Content-Type: application/json; charset=UTF-8\r\n\r\n");
            writeStr(meta + "\r\n");

            writeStr("--" + boundary + "\r\n");
            writeStr("Content-Type: application/pdf\r\n\r\n");
            ms.Write(fileBytes, 0, fileBytes.Length);
            writeStr("\r\n");

            writeStr("--" + boundary + "--\r\n");

            string uploadUrl = "https://www.googleapis.com/upload/drive/v3/files?uploadType=multipart&fields=id,webViewLink";
            using (var req = new HttpRequestMessage(HttpMethod.Post, uploadUrl))
            {
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                req.Content = new ByteArrayContent(ms.ToArray());
                req.Content.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/related; boundary=" + boundary);

                HttpResponseMessage resp = httpClient.SendAsync(req).GetAwaiter().GetResult();
                string respJson = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                if (!resp.IsSuccessStatusCode)
                {
                    AppendDriveQrLog(pdfPath, "Upload failed HTTP " + (int)resp.StatusCode + " " + resp.ReasonPhrase);
                    AppendDriveQrLog(pdfPath, "Upload response: " + respJson);
                    return null;
                }

                string fileId = GetJsonStringValueLoose(respJson, "id");
                string webViewLink = GetJsonStringValueLoose(respJson, "webViewLink");
                if (string.IsNullOrWhiteSpace(fileId))
                {
                    AppendDriveQrLog(pdfPath, "Upload OK but fileId parse failed. Response: " + respJson);
                    return null;
                }

                AppendDriveQrLog(pdfPath, "Upload OK. fileId=" + fileId + (string.IsNullOrWhiteSpace(webViewLink) ? "" : (" webViewLink=" + webViewLink)));

                try
                {
                    string permUrl = "https://www.googleapis.com/drive/v3/files/" + Uri.EscapeDataString(fileId) + "/permissions";
                    string permBody = "{\"type\":\"anyone\",\"role\":\"reader\"}";
                    using (var permReq = new HttpRequestMessage(HttpMethod.Post, permUrl))
                    {
                        permReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                        permReq.Content = new StringContent(permBody, Encoding.UTF8, "application/json");
                        HttpResponseMessage permResp = httpClient.SendAsync(permReq).GetAwaiter().GetResult();
                        string permJson = permResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        if (!permResp.IsSuccessStatusCode)
                        {
                            AppendDriveQrLog(pdfPath, "Permission failed HTTP " + (int)permResp.StatusCode + " " + permResp.ReasonPhrase);
                            AppendDriveQrLog(pdfPath, "Permission response: " + permJson);
                        }
                    }
                }
                catch
                {
                }

                var result = new DriveUploadResult();
                result.FileId = fileId;
                result.WebViewLink = webViewLink;

                if (string.IsNullOrWhiteSpace(result.WebViewLink))
                {
                    try
                    {
                        string getUrl = "https://www.googleapis.com/drive/v3/files/" + Uri.EscapeDataString(fileId) + "?fields=webViewLink";
                        using (var getReq = new HttpRequestMessage(HttpMethod.Get, getUrl))
                        {
                            getReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                            HttpResponseMessage getResp = httpClient.SendAsync(getReq).GetAwaiter().GetResult();
                            string getJson = getResp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                            if (getResp.IsSuccessStatusCode)
                            {
                                string link = GetJsonStringValueLoose(getJson, "webViewLink");
                                if (!string.IsNullOrWhiteSpace(link))
                                    result.WebViewLink = link;
                                else
                                    AppendDriveQrLog(pdfPath, "Get webViewLink OK but empty. Response: " + getJson);
                            }
                            else
                            {
                                AppendDriveQrLog(pdfPath, "Get webViewLink failed HTTP " + (int)getResp.StatusCode + " " + getResp.ReasonPhrase);
                                AppendDriveQrLog(pdfPath, "Get webViewLink response: " + getJson);
                            }
                        }
                    }
                    catch
                    {
                    }
                }

                if (string.IsNullOrWhiteSpace(result.WebViewLink))
                {
                    result.WebViewLink = "https://drive.google.com/file/d/" + fileId + "/view?usp=sharing";
                    AppendDriveQrLog(pdfPath, "Fallback link used: " + result.WebViewLink);
                }

                return result;
            }
        }
    }

    private static void StampQrOnFirstPage(string pdfPath, string url)
    {
        if (string.IsNullOrWhiteSpace(pdfPath) || !File.Exists(pdfPath) || string.IsNullOrWhiteSpace(url))
            return;

        string tempPath = Path.Combine(Path.GetDirectoryName(pdfPath), Path.GetFileNameWithoutExtension(pdfPath) + "_tmp" + Path.GetExtension(pdfPath));

        try
        {
            using (var reader = new PdfReader(pdfPath))
            using (var fsOut = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var stamper = new PdfStamper(reader, fsOut))
            {
                PdfContentByte cb = stamper.GetOverContent(1);
                BarcodeQRCode qr = new BarcodeQRCode(url, 150, 150, null);
                iTextSharp.text.Image qrImg = qr.GetImage();
                qrImg.ScaleToFit(70f, 70f);

                var pageSize = reader.GetPageSize(1);
                float pageW = pageSize.Width;
                float pageH = pageSize.Height;

                float x = (pageW * 0.5f) - 35f;
                float y = pageH - 250f;

                qrImg.SetAbsolutePosition(x, y);
                cb.AddImage(qrImg);
            }

            string backupPath = pdfPath + ".bak";
            try
            {
                if (File.Exists(backupPath))
                    File.Delete(backupPath);
            }
            catch
            {
            }

            bool replaced = false;
            try
            {
                File.Replace(tempPath, pdfPath, backupPath, true);
                replaced = true;
            }
            catch
            {
                replaced = false;
            }

            if (!replaced)
            {
                try
                {
                    File.Delete(pdfPath);
                    File.Move(tempPath, pdfPath);
                }
                catch
                {
                }
            }

            try
            {
                if (File.Exists(backupPath))
                    File.Delete(backupPath);
            }
            catch
            {
            }
        }
        catch
        {
            try
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }
            catch
            {
            }
        }
    }

    private static async Task<(double lat, double lon)> GetLatLonFromIpApiAsync()
    {
        try
        {
            string ipApiJson = await httpClient.GetStringAsync("https://ip-api.com/json/?fields=status,message,lat,lon").ConfigureAwait(false);
            if (GetJsonStringValue(ipApiJson, "status") != "success")
                return (double.NaN, double.NaN);

            return (GetJsonDoubleValue(ipApiJson, "lat"), GetJsonDoubleValue(ipApiJson, "lon"));
        }
        catch
        {
            return (double.NaN, double.NaN);
        }
    }

    private static async Task<string> GetLocationFromIpApiAsync()
    {
        try
        {
            string ipApiJson = await httpClient.GetStringAsync("https://ip-api.com/json/?fields=status,message,city,regionName,country").ConfigureAwait(false);
            if (GetJsonStringValue(ipApiJson, "status") != "success")
                return "";

            string city = GetJsonStringValue(ipApiJson, "city");
            string country = GetJsonStringValue(ipApiJson, "country");

            string loc = "";
            if (!string.IsNullOrWhiteSpace(city)) loc = city;
            if (!string.IsNullOrWhiteSpace(country)) loc = string.IsNullOrWhiteSpace(loc) ? country : (loc + ", " + country);
            return loc;
        }
        catch
        {
            return "";
        }
    }

    private static async Task<string> ReverseGeocodeToDistrictLocationAsync(double lat, double lon)
    {
        try
        {
            if (double.IsNaN(lat) || double.IsNaN(lon) || double.IsInfinity(lat) || double.IsInfinity(lon))
                return "";

            string reverseUrl = "https://nominatim.openstreetmap.org/reverse?format=jsonv2&lat=" +
                                lat.ToString(CultureInfo.InvariantCulture) +
                                "&lon=" +
                                lon.ToString(CultureInfo.InvariantCulture) +
                                "&zoom=10&addressdetails=1";

            string reverseJson = await httpClient.GetStringAsync(reverseUrl).ConfigureAwait(false);
            string addressJson = GetJsonObjectJson(reverseJson, "address");

            string place = "";
            if (!string.IsNullOrWhiteSpace(addressJson))
            {
                string[] placeKeys = new string[] { "state_district", "county", "district", "city", "town", "village", "suburb" };
                foreach (string k in placeKeys)
                {
                    place = GetJsonStringValue(addressJson, k);
                    if (!string.IsNullOrWhiteSpace(place))
                        break;
                }
            }

            string country = GetJsonStringValue(addressJson, "country");
            if (string.IsNullOrWhiteSpace(country))
                country = GetJsonStringValue(reverseJson, "country");

            string loc = "";
            if (!string.IsNullOrWhiteSpace(place)) loc = place;
            if (!string.IsNullOrWhiteSpace(country)) loc = string.IsNullOrWhiteSpace(loc) ? country : (loc + ", " + country);
            if (!string.IsNullOrWhiteSpace(loc))
                return loc;

            return await ReverseGeocodeToLocationAsync(lat, lon).ConfigureAwait(false);
        }
        catch
        {
            try
            {
                return await ReverseGeocodeToLocationAsync(lat, lon).ConfigureAwait(false);
            }
            catch
            {
                return "";
            }
        }
    }

    private static async Task<(double lat, double lon)> GetLatLonFromIpApiCoAsync()
    {
        try
        {
            string ipApiCoJson = await httpClient.GetStringAsync("https://ipapi.co/json/").ConfigureAwait(false);
            double lat = GetJsonDoubleValue(ipApiCoJson, "latitude");
            double lon = GetJsonDoubleValue(ipApiCoJson, "longitude");
            return (lat, lon);
        }
        catch
        {
            return (double.NaN, double.NaN);
        }
    }

    private static async Task<string> GetLocationFromIpApiCoAsync()
    {
        try
        {
            string ipApiCoJson = await httpClient.GetStringAsync("https://ipapi.co/json/").ConfigureAwait(false);
            string city = GetJsonStringValue(ipApiCoJson, "city");
            string country = GetJsonStringValue(ipApiCoJson, "country_name");

            string loc = "";
            if (!string.IsNullOrWhiteSpace(city)) loc = city;
            if (!string.IsNullOrWhiteSpace(country)) loc = string.IsNullOrWhiteSpace(loc) ? country : (loc + ", " + country);
            return loc;
        }
        catch
        {
            return "";
        }
    }

    private static async Task<string> ReverseGeocodeToLocationAsync(double lat, double lon)
    {
        try
        {
            if (double.IsNaN(lat) || double.IsNaN(lon) || double.IsInfinity(lat) || double.IsInfinity(lon))
                return "";

            string reverseUrl = "https://geocoding-api.open-meteo.com/v1/reverse?latitude=" + lat.ToString(CultureInfo.InvariantCulture) +
                                "&longitude=" + lon.ToString(CultureInfo.InvariantCulture) +
                                "&language=en&format=json";
            string reverseJson = await httpClient.GetStringAsync(reverseUrl).ConfigureAwait(false);
            string firstResultJson = GetFirstResultObjectJson(reverseJson);

            string name = GetJsonStringValue(firstResultJson, "name");
            string country = GetJsonStringValue(firstResultJson, "country");

            string loc = "";
            if (!string.IsNullOrWhiteSpace(name)) loc = name;
            if (!string.IsNullOrWhiteSpace(country)) loc = string.IsNullOrWhiteSpace(loc) ? country : (loc + ", " + country);
            return loc;
        }
        catch
        {
            return "";
        }
    }

    private static string SelectBestLocation(string loc1, string loc2)
    {
        if (string.IsNullOrWhiteSpace(loc1) && string.IsNullOrWhiteSpace(loc2))
            return "";
        if (string.IsNullOrWhiteSpace(loc1))
            return loc2;
        if (string.IsNullOrWhiteSpace(loc2))
            return loc1;

        return loc1.Length >= loc2.Length ? loc1 : loc2;
    }

    private static (double lat, double lon) SelectBestLatLon(double lat1, double lon1, double lat2, double lon2, bool useSecond)
    {
        if (useSecond)
            return (lat2, lon2);
        return (lat1, lon1);
    }

    private static double GetTemperatureFromCurrentScope(string json)
    {
        if (string.IsNullOrEmpty(json))
            return double.NaN;

        int currentIdx = json.IndexOf("\"current\"", StringComparison.OrdinalIgnoreCase);
        if (currentIdx < 0)
            return double.NaN;

        int tempIdx = json.IndexOf("\"temperature_2m\"", currentIdx, StringComparison.OrdinalIgnoreCase);
        if (tempIdx < 0)
            return double.NaN;

        int colonIdx = json.IndexOf(':', tempIdx);
        if (colonIdx < 0)
            return double.NaN;

        int idx = colonIdx + 1;
        while (idx < json.Length && (char.IsWhiteSpace(json[idx]) || json[idx] == '"')) idx++;
        if (idx >= json.Length)
            return double.NaN;

        int end = idx;
        while (end < json.Length && (char.IsDigit(json[end]) || json[end] == '.' || json[end] == '-' || json[end] == '+')) end++;
        if (end <= idx)
            return double.NaN;

        string token = json.Substring(idx, end - idx);
        if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            return value;
        return double.NaN;
    }

    private static string GetFirstResultObjectJson(string json)
    {
        if (string.IsNullOrEmpty(json))
            return "";

        int resultsIdx = json.IndexOf("\"results\"", StringComparison.OrdinalIgnoreCase);
        if (resultsIdx < 0)
            return "";

        int objStart = json.IndexOf('{', resultsIdx);
        if (objStart < 0)
            return "";

        int depth = 0;
        for (int i = objStart; i < json.Length; i++)
        {
            if (json[i] == '{') depth++;
            else if (json[i] == '}')
            {
                depth--;
                if (depth == 0)
                    return json.Substring(objStart, i - objStart + 1);
            }
        }

        return "";
    }

    private static string GetJsonObjectJson(string json, string objectKey)
    {
        if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(objectKey))
            return "";

        string needle = "\"" + objectKey + "\":";
        int idx = json.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return "";
        idx += needle.Length;

        while (idx < json.Length && char.IsWhiteSpace(json[idx])) idx++;
        if (idx >= json.Length || json[idx] != '{')
            return "";

        int start = idx;
        int depth = 0;
        for (int i = start; i < json.Length; i++)
        {
            if (json[i] == '{') depth++;
            else if (json[i] == '}')
            {
                depth--;
                if (depth == 0)
                    return json.Substring(start, i - start + 1);
            }
        }

        return "";
    }

    private static string GetJsonStringValue(string json, string key)
    {
        if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key))
            return "";

        string needle = "\"" + key + "\":";
        int idx = json.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return "";
        idx += needle.Length;

        while (idx < json.Length && char.IsWhiteSpace(json[idx])) idx++;
        if (idx >= json.Length || json[idx] != '\"')
            return "";
        idx++;
        int end = json.IndexOf('"', idx);
        if (end < 0)
            return "";

        return json.Substring(idx, end - idx);
    }

    private static double GetJsonDoubleValue(string json, string key)
    {
        if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(key))
            return double.NaN;

        string needle = "\"" + key + "\":";
        int idx = json.IndexOf(needle, StringComparison.OrdinalIgnoreCase);
        if (idx < 0)
            return double.NaN;
        idx += needle.Length;

        while (idx < json.Length && (char.IsWhiteSpace(json[idx]) || json[idx] == '"')) idx++;
        if (idx >= json.Length)
            return double.NaN;

        int end = idx;
        while (end < json.Length && (char.IsDigit(json[end]) || json[end] == '.' || json[end] == '-' || json[end] == '+')) end++;
        string token = json.Substring(idx, end - idx);
        if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            return value;
        return double.NaN;
    }

    private const float ReportLeftMargin = 15f;
    private const float ReportRightMargin = 15f;
    private const float BaseTopMargin = 30f;
    private const float BaseBottomMargin = 30f;
    private const int HeaderReservedLines = 10;
    private const int FooterReservedLines = 4;
    private const int HeaderSpacingLines = 10;
    private const float ApproxLineHeight = 14f;
    private const float BlockStartReserveHeight = (FooterReservedLines + 3) * ApproxLineHeight;

    private static Document CreateReportDocument()
    {
        float top = BaseTopMargin + (HeaderSpacingLines * ApproxLineHeight);
        float bottom = BaseBottomMargin + (FooterReservedLines * ApproxLineHeight);
        return new Document(PageSize.A4, ReportLeftMargin, ReportRightMargin, top, bottom);
    }

    private static void AddHeaderSpacing(Document doc, int lineCount)
    {
        if (lineCount <= 0) return;
        for (int i = 0; i < lineCount; i++)
            doc.Add(new Paragraph(" "));
    }

    private static void EnsureSpaceForBlock(Document doc, PdfWriter writer, float requiredHeight)
    {
        float currentY = writer.GetVerticalPosition(true);
        if (currentY - requiredHeight < doc.BottomMargin)
        {
            doc.NewPage();
        }
    }

    private static void AddBlankLineIfSpace(Document doc, PdfWriter writer, float approxHeight)
    {
        float currentY = writer.GetVerticalPosition(true);
        if (currentY - approxHeight < doc.BottomMargin)
            return;
        doc.Add(new Paragraph(" "));
    }

    private static string TruncateToFitWidth(string text, PdfFont font, float maxWidthPoints)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        text = text.Replace("\r", " ").Replace("\n", " ");

        if (maxWidthPoints <= 0)
            return text;

        BaseFont bf = null;
        try { bf = font?.BaseFont; } catch { }
        if (bf == null)
            return TruncateSingleLine(text, 20);

        float width = 0f;
        try { width = bf.GetWidthPoint(text, font.Size); } catch { width = 0f; }
        if (width > 0f && width <= maxWidthPoints)
            return text;

        const string suffix = "...";
        string candidate = text;
        while (candidate.Length > 0)
        {
            string probe = candidate + suffix;
            float w = 0f;
            try { w = bf.GetWidthPoint(probe, font.Size); } catch { w = 0f; }
            if (w > 0f && w <= maxWidthPoints)
                return probe;
            candidate = candidate.Substring(0, candidate.Length - 1);
        }

        return "";
    }

    private static string FormatAgeYearsMonths(object ageObj)
    {
        if (ageObj == null || ageObj == DBNull.Value)
            return string.Empty;

        double age;
        if (!double.TryParse(Convert.ToString(ageObj, CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture, out age))
            return Convert.ToString(ageObj);

        int years = (int)Math.Floor(age);
        int months = (int)Math.Round((age - years) * 10.0);
        if (months >= 10)
        {
            years += 1;
            months = 0;
        }

        if (months <= 0)
            return years + " Y";

        return years + " Y " + months + " M";
    }

    private static string TruncateSingleLine(string text, int maxChars)
    {
        if (string.IsNullOrEmpty(text))
            return "";
        text = text.Replace("\r", " ").Replace("\n", " ");
        if (maxChars <= 0 || text.Length <= maxChars)
            return text;
        if (maxChars <= 3)
            return text.Substring(0, maxChars);
        return text.Substring(0, maxChars - 3) + "...";
    }

    private static readonly string Key = "BalvantInfoTech1";

    public static string Encrypt(string text)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(Key);
            aes.IV = Encoding.UTF8.GetBytes(Key);

            using (var ms = new MemoryStream())
            using (var encryptor = aes.CreateEncryptor())
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(text);
                sw.Close();
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    public static string Decrypt(string cipherText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(Key);
            aes.IV = Encoding.UTF8.GetBytes(Key);

            using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
            using (var decryptor = aes.CreateDecryptor())
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (var sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }

    public static void GeneratePatientReportOrgnl(int patientId, string connectionString, string outputPath)
    {
        GeneratePatientReportOrgnl(patientId, connectionString, outputPath, true);
    }

    public static void GeneratePatientReportOrgnlWithDriveQr(int patientId, string connectionString, string outputPath, string serviceAccountJsonPath)
    {
        GeneratePatientReportOrgnl(patientId, connectionString, outputPath, false);

        if (string.IsNullOrWhiteSpace(serviceAccountJsonPath) || !File.Exists(serviceAccountJsonPath))
        {
            AppendDriveQrLog(outputPath, "Service account JSON not found: " + serviceAccountJsonPath);
            return;
        }

        try
        {
            string json = "";
            try { json = File.ReadAllText(serviceAccountJsonPath); } catch { json = ""; }

            DriveUploadResult uploadResult = null;
            string accessTokenForUpdate = "";
            if (LooksLikeOAuthClientJson(json) && !LooksLikeServiceAccountJson(json))
            {
                AppendDriveQrLog(outputPath, "Using OAuth Drive upload.");
                string accessToken = GetOAuthAccessTokenFromCacheOrRefresh(serviceAccountJsonPath, outputPath);
                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    accessTokenForUpdate = accessToken;
                    uploadResult = UploadPdfToDriveAndMakePublicWithAccessToken(outputPath, accessToken);
                }
            }
            else
            {
                AppendDriveQrLog(outputPath, "Using Service Account Drive upload.");
                uploadResult = UploadPdfToDriveAndMakePublic(outputPath, serviceAccountJsonPath);
                try { accessTokenForUpdate = GetServiceAccountAccessToken(serviceAccountJsonPath); } catch { accessTokenForUpdate = ""; }
            }

            string webViewLink = uploadResult != null ? uploadResult.WebViewLink : "";
            string fileId = uploadResult != null ? uploadResult.FileId : "";

            if (!string.IsNullOrWhiteSpace(webViewLink) && !string.IsNullOrWhiteSpace(fileId))
            {
                AppendDriveQrLog(outputPath, "Drive upload OK. webViewLink=" + webViewLink);
                StampQrOnFirstPage(outputPath, webViewLink);
                AppendDriveQrLog(outputPath, "QR stamped on first page.");

                if (!string.IsNullOrWhiteSpace(accessTokenForUpdate))
                {
                    string drivePdfPath = CreateDriveHeaderPdfCopy(outputPath);
                    try
                    {
                        bool updated = UpdateDriveFileContent(string.IsNullOrWhiteSpace(drivePdfPath) ? outputPath : drivePdfPath, accessTokenForUpdate, fileId);
                        AppendDriveQrLog(outputPath, "Drive update after QR stamp: " + (updated ? "OK" : "FAILED"));
                    }
                    finally
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(drivePdfPath) && File.Exists(drivePdfPath))
                                File.Delete(drivePdfPath);
                        }
                        catch
                        {
                        }
                    }
                }
                else
                {
                    AppendDriveQrLog(outputPath, "Drive update skipped: access token empty.");
                }
            }
            else
            {
                AppendDriveQrLog(outputPath, "Drive upload failed: empty link returned.");
            }
        }
        catch (Exception ex)
        {
            AppendDriveQrLog(outputPath, "Drive/QR exception: " + ex.Message);
        }

        try
        {
            if (File.Exists(outputPath))
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName = outputPath,
                    UseShellExecute = true
                });
            }
        }
        catch
        {
        }
    }

    
    public static void GeneratePatientReportOrgnl(int patientId, string connectionString, string outputPath, bool showMessages)
    {
        DataTable patientData = new DataTable();
        DataTable testData = new DataTable();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // Fetch patient info
            SqlDataAdapter patientAdapter = new SqlDataAdapter("SELECT * FROM PATIENTS WHERE P_BILL_NO = @billno", conn);
            patientAdapter.SelectCommand.Parameters.AddWithValue("@billno", patientId);
            patientAdapter.Fill(patientData);

            // Fetch test data (investigation + subinvestigation) for that patient
            SqlDataAdapter testAdapter = new SqlDataAdapter(@"
            SELECT 
                pt.PT_NAME,
                pt.PT_RESULT,
                COALESCE(pt.PT_UNIT, inv.INV_UNIT, si.SI_UNIT) AS PT_UNIT,
                COALESCE(pt.PT_MINVALUE, inv.INV_MINVALUE, si.SI_MINVALUE) AS PT_MINVALUE,
                COALESCE(pt.PT_MAXVALUE, inv.INV_MAXVALUE, si.SI_MAXVALUE) AS PT_MAXVALUE,
                pt.SI_HEADER,
                pt.PT_TYPE,
                pt.PT_ANTIGEN,
                pt.PT_T20,
                pt.PT_T40,
                pt.PT_T80,
                pt.PT_T160,
                pt.PT_T320,
                pt.INV_IDS,
                pt.SI_IDS,
                pt.MT_IDS,
                mt.MT_NAME
            FROM PATIENT_TEST pt
            LEFT JOIN MASTERTEST mt ON pt.MT_IDS = mt.MT_ID
            LEFT JOIN INVESTIGATION inv ON pt.INV_IDS = inv.INV_ID
            LEFT JOIN SUBINVESTIGATION si ON pt.SI_IDS = si.SI_ID
            WHERE pt.PT_IDS = @billno", conn);

            testAdapter.SelectCommand.Parameters.AddWithValue("@billno", patientId);
            testAdapter.Fill(testData);
        }

        if (patientData.Rows.Count == 0)
        {
            if (showMessages)
            {
                MessageBox.Show("Patient not found.", "PatientReport", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            throw new InvalidOperationException("Patient not found.");
        }

        DataRow row = patientData.Rows[0];

        Document doc = CreateReportDocument();
        PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outputPath, FileMode.Create));
        doc.Open();

        PdfFont boldFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12, PdfFont.BOLD);
        PdfFont valueFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 11);
        PdfFont tableValueFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 11);
        PdfFont tableBoldValueFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 11, PdfFont.BOLD);
        //PdfFont redUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.BOLD, BaseColor.RED);
        PdfFont redUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.BOLD | PdfFont.UNDERLINE, BaseColor.RED);

        PdfFont blueUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.UNDERLINE, BaseColor.BLUE);

        PdfPTable headerTable = new PdfPTable(5);
        headerTable.WidthPercentage = 98;
        headerTable.HorizontalAlignment = Element.ALIGN_CENTER;
        headerTable.SetWidths(new float[] { 57f, 47f, 56f, 50f, 40f });

        const float HeaderPadTop = 2.5f;
        const float HeaderPadBottom = 7.5f;
        PdfPCell MakeCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.NO_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderTopCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.TOP_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderTopLeftCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.TOP_BORDER | PdfRectangle.LEFT_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderTopRightCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.TOP_BORDER | PdfRectangle.RIGHT_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderLeftCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.LEFT_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderRightCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.RIGHT_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderDownLeftCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.BOTTOM_BORDER | PdfRectangle.LEFT_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderDownRightCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.BOTTOM_BORDER | PdfRectangle.RIGHT_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };
        PdfPCell BorderDownCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.BOTTOM_BORDER, PaddingTop = HeaderPadTop, PaddingBottom = HeaderPadBottom };

        headerTable.AddCell(BorderTopLeftCell("    NAME : ", boldFont));
        headerTable.AddCell(BorderTopCell($"{row["P_TITLE"]} {row["P_NAME"]}", valueFont));
        headerTable.AddCell(BorderTopCell(" ", boldFont));
        headerTable.AddCell(BorderTopCell("GIVEN DATE : ", boldFont));
        headerTable.AddCell(BorderTopRightCell(DateTime.Now.ToString("yyyy-MM-dd"), valueFont));

        headerTable.AddCell(BorderLeftCell("    AGE / SEX : ", boldFont));
        headerTable.AddCell(MakeCell($"{FormatAgeYearsMonths(row["P_AGE"])} / {row["P_MALE"]}", valueFont));
        headerTable.AddCell(MakeCell(" ", valueFont));
        headerTable.AddCell(MakeCell("REPORT DATE : ", boldFont));
        headerTable.AddCell(BorderRightCell(DateTime.Now.ToString("yyyy-MM-dd"), valueFont));

        headerTable.AddCell(BorderLeftCell("    REF BY : ", boldFont));
        headerTable.AddCell(MakeCell(row["P_REF"].ToString(), valueFont));
        headerTable.AddCell(MakeCell(" ", valueFont));
        headerTable.AddCell(MakeCell("TIME : ", boldFont));
        headerTable.AddCell(BorderRightCell(DateTime.Now.ToString("hh:mm tt"), valueFont));


        PdfPCell cell1 = BorderDownLeftCell("    INVESTIGATION : ", boldFont);
        cell1.PaddingBottom = 10f;
        headerTable.AddCell(cell1);

        float availableWidth = doc.PageSize.Width - doc.LeftMargin - doc.RightMargin;
        float tableWidth = availableWidth * (headerTable.WidthPercentage / 100f);
        float invValueColWidth = tableWidth * (47f / (57f + 47f + 56f + 50f + 40f));
        float invValueMaxTextWidth = invValueColWidth - 10f;

        string invHeaderText = "";
        try { invHeaderText = TruncateToFitWidth(row["P_INVESTIGATION"]?.ToString(), valueFont, invValueMaxTextWidth); }
        catch { invHeaderText = ""; }

        PdfPCell cell2 = BorderDownCell(invHeaderText, valueFont);
        cell2.PaddingBottom = 10f;
        cell2.NoWrap = true;
        headerTable.AddCell(cell2);

        PdfPCell cell3 = BorderDownCell(" ", valueFont);
        cell3.PaddingBottom = 10f;
        headerTable.AddCell(cell3);

        PdfPCell cell4 = BorderDownCell("SR NO : ", boldFont);
        cell4.PaddingBottom = 10f;
        headerTable.AddCell(cell4);

        PdfPCell cell5 = BorderDownRightCell(row["P_BILL_NO"].ToString(), valueFont);
        cell5.PaddingBottom = 10f;
        headerTable.AddCell(cell5);

        
        doc.Add(headerTable);
       // doc.Add(new Paragraph(" "));

        //MessageBox.Show("13");
        // ---------------- SECTION 1+2: Print MasterTest wise (Investigations then SubInvestigations) ----------------
        var masterGroups = testData.AsEnumerable()
            .GroupBy(r => r["MT_IDS"] == DBNull.Value ? 0 : Convert.ToInt32(r["MT_IDS"]))
            .Select(g => new
            {
                MtId = g.Key,
                MtName = g.Select(r => r["MT_NAME"]?.ToString()).FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))
                         ?? (g.Key > 0 ? $"TEST {g.Key}" : "TEST"),
                Rows = g
            });

        foreach (var mtGroup in masterGroups)
        {
            EnsureSpaceForBlock(doc, writer, BlockStartReserveHeight);

            Paragraph mtHeader = new Paragraph(mtGroup.MtName.ToUpper(), redUnderline);
            mtHeader.Alignment = Element.ALIGN_CENTER;
            doc.Add(mtHeader);
            doc.Add(new Paragraph(" "));

            var widalRows = mtGroup.Rows
                .Where(r => string.Equals(r["SI_HEADER"]?.ToString(), "WIDAL TEST", StringComparison.OrdinalIgnoreCase))
                .Where(r => r["PT_ANTIGEN"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["PT_ANTIGEN"]?.ToString()))
                .ToList();

            var invRows = mtGroup.Rows.Where(r => r["INV_IDS"] != DBNull.Value && r["SI_IDS"] == DBNull.Value).ToList();

            DataRow widalInvestigationResultRow = null;
            if (widalRows.Count > 0)
            {
                try
                {
                    widalInvestigationResultRow = invRows
                        .FirstOrDefault(r => !string.IsNullOrWhiteSpace(r["PT_NAME"]?.ToString())
                                             && (r["PT_NAME"].ToString().IndexOf("INTERPRET", StringComparison.OrdinalIgnoreCase) >= 0
                                                 || r["PT_NAME"].ToString().IndexOf("WIDAL", StringComparison.OrdinalIgnoreCase) >= 0));
                    if (widalInvestigationResultRow != null)
                        invRows.Remove(widalInvestigationResultRow);
                }
                catch
                {
                }
            }
            if (invRows.Count > 0)
            {
                PdfPTable invTable = new PdfPTable(5);
                invTable.WidthPercentage = 94;
                invTable.HorizontalAlignment = Element.ALIGN_CENTER;
                invTable.SetWidths(new float[] { 31f, 7f, 15f, 15f, 27f });

                string[] headers = { "INVESTIGATION", "L/H", "RESULT", "UNIT", "NORMAL RANGE" };
                foreach (var header in headers)
                {
                    PdfPCell headerCell = new PdfPCell(new Phrase(header, boldFont))
                    {
                        Border = PdfRectangle.NO_BORDER,
                        PaddingBottom = 8f
                    };
                    invTable.AddCell(headerCell);
                }

                foreach (var roww in invRows)
                {
                    string invName = roww["PT_NAME"]?.ToString();
                    string resultStr = roww["PT_RESULT"]?.ToString();
                    string unit = roww["PT_UNIT"]?.ToString();

                    float min = 0f, max = 0f, resultVal = 0f;
                    bool isNumericResult = float.TryParse(resultStr, out resultVal);

                    bool hasMin = roww["PT_MINVALUE"] != DBNull.Value;
                    bool hasMax = roww["PT_MAXVALUE"] != DBNull.Value;

                    if (hasMin)
                        min = Convert.ToSingle(roww["PT_MINVALUE"]);
                    if (hasMax)
                        max = Convert.ToSingle(roww["PT_MAXVALUE"]);

                    string range = (hasMin && hasMax) ? $"{min} to {max} {unit}" : "";

                    PdfFont resultFont = tableValueFont;
                    string lhFlag = "";

                    if (isNumericResult && hasMin && hasMax)
                    {
                        if (resultVal < min)
                        {
                            resultFont = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 11, PdfFont.BOLD, BaseColor.BLUE);
                            lhFlag = "L";
                        }
                        else if (resultVal > max)
                        {
                            resultFont = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 11, PdfFont.BOLD, BaseColor.RED);
                            lhFlag = "H";
                        }
                    }

                    invTable.AddCell(new PdfPCell(new Phrase(invName, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    invTable.AddCell(new PdfPCell(new Phrase(lhFlag, resultFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    invTable.AddCell(new PdfPCell(new Phrase(resultStr, resultFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    invTable.AddCell(new PdfPCell(new Phrase(unit, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    invTable.AddCell(new PdfPCell(new Phrase(range, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                }

                doc.Add(invTable);
            }

            var siGroups = mtGroup.Rows
                .Where(r => r["SI_IDS"] != DBNull.Value)
                .Where(r => !(string.Equals(r["SI_HEADER"]?.ToString(), "WIDAL TEST", StringComparison.OrdinalIgnoreCase)
                              && r["PT_ANTIGEN"] != DBNull.Value
                              && !string.IsNullOrWhiteSpace(r["PT_ANTIGEN"]?.ToString())))
                .GroupBy(r => r["SI_HEADER"]?.ToString() ?? string.Empty)
                .Where(g => !string.IsNullOrWhiteSpace(g.Key));

            foreach (var siGroup in siGroups)
            {
                EnsureSpaceForBlock(doc, writer, BlockStartReserveHeight);

                doc.Add(new Paragraph(" " + siGroup.Key, blueUnderline));
                doc.Add(new Paragraph(" "));

                PdfPTable siTable = new PdfPTable(5);
                siTable.WidthPercentage = 94;
                siTable.HorizontalAlignment = Element.ALIGN_CENTER;
                siTable.SetWidths(new float[] { 31f, 7f, 15f, 15f, 27f });

                string[] headers = { "SUB-INVESTIGATION", "L/H", "RESULT", "UNIT", "NORMAL RANGE" };
                foreach (var header in headers)
                {
                    PdfPCell headerCell = new PdfPCell(new Phrase(header, boldFont))
                    {
                        Border = PdfRectangle.NO_BORDER,
                        PaddingBottom = 8f
                    };
                    siTable.AddCell(headerCell);
                }

                foreach (var rows in siGroup)
                {
                    string siName = rows["PT_NAME"]?.ToString();
                    string resultStr = rows["PT_RESULT"]?.ToString();
                    string unit = rows["PT_UNIT"]?.ToString();

                    float min = 0f, max = 0f, resultVal = 0f;
                    bool isNumericResult = float.TryParse(resultStr, out resultVal);

                    bool hasMin = rows["PT_MINVALUE"] != DBNull.Value;
                    bool hasMax = rows["PT_MAXVALUE"] != DBNull.Value;

                    if (hasMin)
                        min = Convert.ToSingle(rows["PT_MINVALUE"]);
                    if (hasMax)
                        max = Convert.ToSingle(rows["PT_MAXVALUE"]);

                    string range = (hasMin && hasMax) ? $"{min} to {max} {unit}" : "";

                    PdfFont resultFont = tableValueFont;
                    string lhFlag = "";

                    if (isNumericResult && hasMin && hasMax)
                    {
                        if (resultVal < min)
                        {
                            resultFont = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 11, PdfFont.BOLD, BaseColor.BLUE);
                            lhFlag = "L";
                        }
                        else if (resultVal > max)
                        {
                            resultFont = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 11, PdfFont.BOLD, BaseColor.RED);
                            lhFlag = "H";
                        }
                    }

                    siTable.AddCell(new PdfPCell(new Phrase(siName, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    siTable.AddCell(new PdfPCell(new Phrase(lhFlag, resultFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    siTable.AddCell(new PdfPCell(new Phrase(resultStr, resultFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    siTable.AddCell(new PdfPCell(new Phrase(unit, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                    siTable.AddCell(new PdfPCell(new Phrase(range, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 9f });
                }

                doc.Add(siTable);
                AddBlankLineIfSpace(doc, writer, ApproxLineHeight);
            }

            if (widalRows.Count > 0)
            {
                EnsureSpaceForBlock(doc, writer, BlockStartReserveHeight);

                Paragraph widalHeader = new Paragraph("WIDAL TEST", blueUnderline);
                doc.Add(widalHeader);
                doc.Add(new Paragraph(" "));

                PdfPTable widalTable = new PdfPTable(6);
                widalTable.WidthPercentage = 94;
                widalTable.HorizontalAlignment = Element.ALIGN_CENTER;
                widalTable.SetWidths(new float[] { 30f, 14f, 14f, 14f, 14f, 14f });

                PdfFont widalHeaderFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12, PdfFont.BOLD);
                PdfFont widalCellFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12);

                widalTable.AddCell(new PdfPCell(new Phrase("ANTIGEN", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_LEFT });
                widalTable.AddCell(new PdfPCell(new Phrase("1/20", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase("1/40", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase("1/80", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase("1/160", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase("1/320", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });

                foreach (var r in widalRows)
                {
                    string antigen = r["PT_ANTIGEN"]?.ToString();
                    string t20 = r["PT_T20"]?.ToString();
                    string t40 = r["PT_T40"]?.ToString();
                    string t80 = r["PT_T80"]?.ToString();
                    string t160 = r["PT_T160"]?.ToString();
                    string t320 = r["PT_T320"]?.ToString();

                    widalTable.AddCell(new PdfPCell(new Phrase(antigen, widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 6f, HorizontalAlignment = Element.ALIGN_LEFT });
                    widalTable.AddCell(new PdfPCell(new Phrase(t20, widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 6f, HorizontalAlignment = Element.ALIGN_CENTER });
                    widalTable.AddCell(new PdfPCell(new Phrase(t40, widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 6f, HorizontalAlignment = Element.ALIGN_CENTER });
                    widalTable.AddCell(new PdfPCell(new Phrase(t80, widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 6f, HorizontalAlignment = Element.ALIGN_CENTER });
                    widalTable.AddCell(new PdfPCell(new Phrase(t160, widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 6f, HorizontalAlignment = Element.ALIGN_CENTER });
                    widalTable.AddCell(new PdfPCell(new Phrase(t320, widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 6f, HorizontalAlignment = Element.ALIGN_CENTER });
                }

                doc.Add(widalTable);

                if (widalInvestigationResultRow != null)
                {
                    try
                    {
                        string widalInvName = widalInvestigationResultRow["PT_NAME"]?.ToString();
                        string widalInvResult = widalInvestigationResultRow["PT_RESULT"]?.ToString();

                        PdfPTable widalResultTable = new PdfPTable(5);
                        widalResultTable.WidthPercentage = 94;
                        widalResultTable.HorizontalAlignment = Element.ALIGN_CENTER;
                        widalResultTable.SetWidths(new float[] { 31f, 7f, 15f, 15f, 27f });

                        widalResultTable.AddCell(new PdfPCell(new Phrase(widalInvName, tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingTop = 8f, PaddingBottom = 6f });
                        widalResultTable.AddCell(new PdfPCell(new Phrase("", tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingTop = 8f, PaddingBottom = 6f });
                        widalResultTable.AddCell(new PdfPCell(new Phrase(widalInvResult, tableBoldValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingTop = 8f, PaddingBottom = 6f });
                        widalResultTable.AddCell(new PdfPCell(new Phrase("", tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingTop = 8f, PaddingBottom = 6f });
                        widalResultTable.AddCell(new PdfPCell(new Phrase("", tableValueFont)) { Border = PdfRectangle.NO_BORDER, PaddingTop = 8f, PaddingBottom = 6f });

                        doc.Add(widalResultTable);
                    }
                    catch
                    {
                    }
                }

                AddBlankLineIfSpace(doc, writer, ApproxLineHeight);
            }
        }

    doc.Close();
        if (showMessages)
        {
            MessageBox.Show("PDF created successfully!\n" + outputPath,
                     "PATIENT REPORT",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Information);
        }

        if (showMessages)
        {
            try
            {
                if (File.Exists(outputPath))
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = outputPath,
                        UseShellExecute = true
                    });
                }
            }
            catch
            {
            }
        }
    }

    public static void GeneratePatientWidalReport(int patientId, string connectionString, string outputPath)
    {
        DataTable patientData = new DataTable();
        DataTable testData = new DataTable();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            // Fetch patient info
            SqlDataAdapter patientAdapter = new SqlDataAdapter("SELECT * FROM PATIENTS WHERE P_BILL_NO = @billno", conn);
            patientAdapter.SelectCommand.Parameters.AddWithValue("@billno", patientId);
            patientAdapter.Fill(patientData);

            // Fetch test data (investigation + subinvestigation) for that patient
            SqlDataAdapter testAdapter = new SqlDataAdapter(@"
            SELECT 
                pt.PT_NAME,
                pt.PT_RESULT,
                pt.PT_UNIT,
                pt.PT_MINVALUE,
                pt.PT_MAXVALUE,
                pt.SI_HEADER,
                pt.MT_IDS,
                pt.PT_TYPE,
                pt.PT_ANTIGEN,
                pt.PT_T20,
                pt.PT_T40,
                pt.PT_T80,
                pt.PT_T160,
                pt.PT_T320,
                mt.MT_NAME,
                inv.INV_NAME,
                inv.INV_UNIT,
                inv.INV_MINVALUE,
                inv.INV_MAXVALUE,
                si.SI_NAME,
                si.SI_UNIT,
                si.SI_MINVALUE,
                si.SI_MAXVALUE
            FROM PATIENT_TEST pt
            LEFT JOIN INVESTIGATION inv ON pt.INV_IDS = inv.INV_ID
            LEFT JOIN SUBINVESTIGATION si ON pt.SI_IDS = si.SI_ID
            LEFT JOIN MASTERTEST mt ON pt.MT_IDS = mt.MT_ID
            WHERE pt.PT_IDS = @billno", conn);

            testAdapter.SelectCommand.Parameters.AddWithValue("@billno", patientId);
            testAdapter.Fill(testData);
        }
        //MessageBox.Show("9");
        if (patientData.Rows.Count == 0)
        {
            MessageBox.Show("Patient not found.", "PatientReport", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            return;
        }

        DataRow row = patientData.Rows[0];

        Document doc = CreateReportDocument();
        PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outputPath, FileMode.Create));
        doc.Open();

        PdfFont boldFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12, PdfFont.BOLD);
        PdfFont valueFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 11);
        //PdfFont redUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.BOLD, BaseColor.RED);
        PdfFont redUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.BOLD | PdfFont.UNDERLINE, BaseColor.RED);

        PdfFont blueUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.UNDERLINE, BaseColor.BLUE);

        PdfPTable headerTable = new PdfPTable(5);
        headerTable.WidthPercentage = 100;
        headerTable.SetWidths(new float[] { 57f, 47f, 56f, 50f, 40f });

        PdfPCell MakeCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.NO_BORDER };
        PdfPCell BorderTopCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.TOP_BORDER };
        PdfPCell BorderTopLeftCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.TOP_BORDER | PdfRectangle.LEFT_BORDER };
        PdfPCell BorderTopRightCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.TOP_BORDER | PdfRectangle.RIGHT_BORDER };
        PdfPCell BorderLeftCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.LEFT_BORDER };
        PdfPCell BorderRightCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.RIGHT_BORDER };
        PdfPCell BorderDownLeftCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.BOTTOM_BORDER | PdfRectangle.LEFT_BORDER };
        PdfPCell BorderDownRightCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.BOTTOM_BORDER | PdfRectangle.RIGHT_BORDER };
        PdfPCell BorderDownCell(string text, PdfFont font) => new PdfPCell(new Phrase(text, font)) { Border = PdfRectangle.BOTTOM_BORDER };

        headerTable.AddCell(BorderTopLeftCell("    NAME : ", boldFont));
        headerTable.AddCell(BorderTopCell($"{row["P_TITLE"]} {row["P_NAME"]}", valueFont));
        headerTable.AddCell(BorderTopCell(" ", boldFont));
        headerTable.AddCell(BorderTopCell("GIVEN DATE : ", boldFont));
        headerTable.AddCell(BorderTopRightCell(DateTime.Now.ToString("yyyy-MM-dd"), valueFont));

        headerTable.AddCell(BorderLeftCell("    AGE / SEX : ", boldFont));
        headerTable.AddCell(MakeCell($"{row["P_AGE"]} / {row["P_MALE"]}", valueFont));
        headerTable.AddCell(MakeCell(" ", valueFont));
        headerTable.AddCell(MakeCell("REPORT DATE : ", boldFont));
        headerTable.AddCell(BorderRightCell(DateTime.Now.ToString("yyyy-MM-dd"), valueFont));

        headerTable.AddCell(BorderLeftCell("    REF BY : ", boldFont));
        headerTable.AddCell(MakeCell(row["P_REF"].ToString(), valueFont));
        headerTable.AddCell(MakeCell(" ", valueFont));
        headerTable.AddCell(MakeCell("TIME : ", boldFont));
        headerTable.AddCell(BorderRightCell(DateTime.Now.ToString("hh:mm tt"), valueFont));

       
        PdfPCell cell1 = BorderDownLeftCell("    INVESTIGATION : ", boldFont);
        cell1.PaddingBottom = 6f; // or 3f
        headerTable.AddCell(cell1);

        PdfPCell cell2 = BorderDownCell(row["P_INVESTIGATION"].ToString(), valueFont);
        cell2.PaddingBottom = 6f;
        headerTable.AddCell(cell2);

        PdfPCell cell3 = BorderDownCell(" ", valueFont);
        cell3.PaddingBottom = 6f;
        headerTable.AddCell(cell3);

        PdfPCell cell4 = BorderDownCell("SR NO : ", boldFont);
        cell4.PaddingBottom = 6f;
        headerTable.AddCell(cell4);

        PdfPCell cell5 = BorderDownRightCell(row["P_BILL_NO"].ToString(), valueFont);
        cell5.PaddingBottom = 6f;
        headerTable.AddCell(cell5);

        doc.Add(headerTable);
        doc.Add(new Paragraph(" "));

        // ---------------- SECTION 3: WIDAL TEST ----------------
        var widalData = testData.AsEnumerable()
            .Where(r => string.Equals(r["SI_HEADER"]?.ToString(), "WIDAL TEST", StringComparison.OrdinalIgnoreCase))
            .Where(r => r["PT_ANTIGEN"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["PT_ANTIGEN"]?.ToString()))
            .ToList();

        if (widalData.Count > 0)
        {
            EnsureSpaceForBlock(doc, writer, BlockStartReserveHeight);

            //MessageBox.Show("10");
            doc.Add(new Paragraph(" "));
            Paragraph widalHeader = new Paragraph("SEROLOGY / IMMUNOLOGY", redUnderline);
            widalHeader.Alignment = Element.ALIGN_CENTER;
            doc.Add(widalHeader);

            doc.Add(new Paragraph(" "));

            // WIDAL Table with 6 Columns
            PdfPTable widalTable = new PdfPTable(6);
            widalTable.WidthPercentage = 100;
            widalTable.SetWidths(new float[] { 30f, 14f, 14f, 14f, 14f, 14f });

            PdfFont widalHeaderFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12, PdfFont.BOLD);
            PdfFont widalCellFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12);

            // Table Header
            widalTable.AddCell(new PdfPCell(new Phrase("ANTIGEN", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_LEFT });
            widalTable.AddCell(new PdfPCell(new Phrase("1/20", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
            widalTable.AddCell(new PdfPCell(new Phrase("1/40", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
            widalTable.AddCell(new PdfPCell(new Phrase("1/80", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
            widalTable.AddCell(new PdfPCell(new Phrase("1/160", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });
            widalTable.AddCell(new PdfPCell(new Phrase("1/320", widalHeaderFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 5f, HorizontalAlignment = Element.ALIGN_CENTER });

            DataRow interpretationRow = null;

            foreach (var rows in widalData)
            {
                string antigen = rows["PT_ANTIGEN"]?.ToString();

                if (string.IsNullOrWhiteSpace(antigen))
                {
                    interpretationRow = rows;
                    continue;
                    //MessageBox.Show("11");
                }

                widalTable.AddCell(new PdfPCell(new Phrase(antigen, widalCellFont)) { Border = PdfRectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_LEFT });
                widalTable.AddCell(new PdfPCell(new Phrase(rows["PT_T20"]?.ToString(), widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 10f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase(rows["PT_T40"]?.ToString(), widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 10f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase(rows["PT_T80"]?.ToString(), widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 10f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase(rows["PT_T160"]?.ToString(), widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 10f, HorizontalAlignment = Element.ALIGN_CENTER });
                widalTable.AddCell(new PdfPCell(new Phrase(rows["PT_T320"]?.ToString(), widalCellFont)) { Border = PdfRectangle.NO_BORDER, PaddingBottom = 10f, HorizontalAlignment = Element.ALIGN_CENTER });
            
            }

            // INTERPRETATION Row at End
            if (interpretationRow != null)
            {
                //MessageBox.Show("12");
                PdfPCell interpLabel = new PdfPCell(new Phrase("INTERPRETATION", widalHeaderFont))
                {
                    Colspan = 1,
                    Border = PdfRectangle.NO_BORDER,
                    PaddingBottom = 10f,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };

                PdfPCell interpValue = new PdfPCell(new Phrase(interpretationRow["PT_RESULT"]?.ToString(), widalCellFont))
                {
                    Colspan = 5,
                    Border = PdfRectangle.NO_BORDER,
                    PaddingBottom = 10f,
                    HorizontalAlignment = Element.ALIGN_LEFT
                };

                widalTable.AddCell(interpLabel);
                widalTable.AddCell(interpValue);
            }

            doc.Add(widalTable);
            doc.Add(new Paragraph(" "));
        }


        doc.Close();
        MessageBox.Show("PDF created successfully!\n" + outputPath,
                 "PATIENT REPORT",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Information);

        System.Diagnostics.Process.Start(outputPath);

    }


    //public static void OPEN_FOLDER1()
    //{
    //    try
    //    {
    //        using (OpenFileDialog openFileDialog = new OpenFileDialog())
    //        {
    //            openFileDialog.Filter = "Excel Files (*.xls;*.xlsx)|*.xls;*.xlsx";
    //            openFileDialog.Title = "Select a file";
    //            if (openFileDialog.ShowDialog() == DialogResult.OK)
    //            {
    //                try
    //                {
    //                    IMPEXCPATH = openFileDialog.FileName;
    //                    ExcelFileName = Path.GetFileName(openFileDialog.FileName);
    //                    WORKBOOK = EXCELAPP.Workbooks.Open(openFileDialog.FileName);
    //                    SHEETNAME = ((Worksheet)WORKBOOK.Sheets[1]).Name;
    //                }
    //                catch (Exception ex)
    //                {
    //                    MessageBox.Show("ERROR IN FINDING IMAGE: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    //                }
    //            }
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //    }
    //    finally
    //    {
    //        if (WORKBOOK != null)
    //        {
    //            WORKBOOK.Close(false);
    //        }
    //        EXCELAPP.Quit();
    //    }


    public static void GeneratePatientReport(int patientId, string connectionString, string outputPath)
    {
        DataTable patientData = new DataTable();
        DataTable testData = new DataTable();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            SqlDataAdapter patientAdapter = new SqlDataAdapter("SELECT * FROM PATIENTS WHERE P_BILL_NO = @billno", conn);
            patientAdapter.SelectCommand.Parameters.AddWithValue("@billno", patientId);
            patientAdapter.Fill(patientData);

            SqlDataAdapter testAdapter = new SqlDataAdapter("SELECT * FROM PATIENT_TEST WHERE PT_IDS = @id", conn);
            testAdapter.SelectCommand.Parameters.AddWithValue("@id", patientId);
            testAdapter.Fill(testData);
        }

        if (patientData.Rows.Count == 0)
        {
            MessageBox.Show("Patient not found.");
            return;
        }

        DataRow row = patientData.Rows[0];

        Document doc = new Document(PageSize.A4, 25, 25, 30, 30);
        PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(outputPath, FileMode.Create));
        doc.Open();

        PdfFont boldFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 12, PdfFont.BOLD);
        PdfFont valueFont = FontFactory.GetFont(FontFactory.TIMES_ROMAN, 11);
        PdfFont redUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.BOLD, BaseColor.RED);
        PdfFont blueUnderline = new PdfFont(PdfFont.FontFamily.TIMES_ROMAN, 13, PdfFont.UNDERLINE, BaseColor.BLUE);

        // --------- HEADER SECTION (2-Column, OutBorder Only) ---------
        PdfPTable headerTable = new PdfPTable(5); // 2 pairs: Label - Value, Label - Value
        headerTable.WidthPercentage = 100;
        headerTable.SetWidths(new float[] { 57f, 47f, 56f, 50f, 40f });

        PdfPCell MakeCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.NO_BORDER;
            return cell;
        }

        PdfPCell BorderTopCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.TOP_BORDER;
            return cell;
        }

        PdfPCell BorderTopLeftCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.TOP_BORDER  | PdfRectangle.LEFT_BORDER ;
            return cell;
        }

        PdfPCell BorderTopRightCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.TOP_BORDER | PdfRectangle.RIGHT_BORDER;
            return cell;
        }

        PdfPCell BorderLeftCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.LEFT_BORDER;
            return cell;
        }

        PdfPCell BorderRightCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.RIGHT_BORDER;
            return cell;
        }

        PdfPCell BorderDownCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.BOTTOM_BORDER ;
            return cell;
        }

        PdfPCell BorderDownLeftCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.BOTTOM_BORDER | PdfRectangle.LEFT_BORDER;
            return cell;
        }

        PdfPCell BorderDownRightCell(string text, PdfFont font)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.Border = PdfRectangle.BOTTOM_BORDER | PdfRectangle.RIGHT_BORDER;
            return cell;
        }
        // Add each row as 2 pairs: Label - Value, Label - Value
        headerTable.AddCell(BorderTopLeftCell("    NAME : ", boldFont));
        headerTable.AddCell(BorderTopCell($"{row["P_TITLE"]} {row["P_NAME"]}", valueFont));
        headerTable.AddCell(BorderTopCell(" ", boldFont));
        headerTable.AddCell(BorderTopCell("GIVEN DATE : ", boldFont));
        headerTable.AddCell(BorderTopRightCell(DateTime.Now.ToString("yyyy-MM-dd"), valueFont));

        headerTable.AddCell(BorderLeftCell("    AGE / SEX : ", boldFont));
        headerTable.AddCell(MakeCell($"{row["P_AGE"]} / {row["P_MALE"]}", valueFont));
        headerTable.AddCell(MakeCell(" ", valueFont));
        headerTable.AddCell(MakeCell("REPORT DATE : ", boldFont));
        headerTable.AddCell(BorderRightCell(DateTime.Now.ToString("yyyy-MM-dd"), valueFont));

  

        headerTable.AddCell(BorderLeftCell("    REF BY : ", boldFont));
        headerTable.AddCell(MakeCell(row["P_REF"].ToString(), valueFont));
        headerTable.AddCell(MakeCell(" ", valueFont));
        headerTable.AddCell(MakeCell("SR/BILL NO : ", boldFont));
        headerTable.AddCell(BorderRightCell(row["P_BILL_NO"].ToString(), valueFont));

        headerTable.AddCell(BorderDownLeftCell("    INVESTIGATION : ", boldFont));
        headerTable.AddCell(BorderDownCell(row["P_INVESTIGATION"].ToString(), valueFont));
        headerTable.AddCell(BorderDownCell(" ", valueFont));
        headerTable.AddCell(BorderDownCell("TIME : ", boldFont));
        headerTable.AddCell(BorderDownRightCell(DateTime.Now.ToString("hh:mm tt"), valueFont));

        doc.Add(headerTable);
        doc.Add(new Paragraph(" "));

        // --------- SECTION TITLE ---------
        doc.Add(new Paragraph("                                                                     HAEMATOLOGY", redUnderline));
        doc.Add(new Paragraph(" "));

        // --------- TEST TABLE ---------
        PdfPTable testTable = new PdfPTable(4);
        testTable.WidthPercentage = 100;
        testTable.SetWidths(new float[] { 35f, 20f, 15f, 30f });

        testTable.AddCell(new Phrase("INVESTIGATION", boldFont));
        testTable.AddCell(new Phrase("RESULT", boldFont));
        testTable.AddCell(new Phrase("UNIT", boldFont));
        testTable.AddCell(new Phrase("NORMAL RANGE", boldFont));

        foreach (DataRow test in testData.Rows)
        {
            string testName = test["PT_NAME"].ToString();
            string result = test["PT_RESULT"].ToString();
            string unit = test["PT_UNIT"].ToString();
            string range = test["PT_NRANGE"].ToString();

            testTable.AddCell(new Phrase(testName, valueFont));
            testTable.AddCell(new Phrase(result, valueFont));
            testTable.AddCell(new Phrase(unit, valueFont));
            testTable.AddCell(new Phrase($"{range} {unit}", valueFont));
        }

        doc.Add(testTable);

        doc.Add(new Paragraph(" "));

        //// --------- OTHER LABEL-VALUE (NO BORDER) ---------
        //PdfPTable extraInfo = new PdfPTable(2);
        //extraInfo.WidthPercentage = 100;
        //extraInfo.SetWidths(new float[] { 25f, 75f });

        //extraInfo.AddCell(MakeCell("Pathologist", boldFont));
        //extraInfo.AddCell(MakeCell(row["P_PATHOLOGIST"].ToString(), valueFont));

        //extraInfo.AddCell(MakeCell("Sample ID", boldFont));
        //extraInfo.AddCell(MakeCell(row["P_SAMPLE_ID"].ToString(), valueFont));

        //extraInfo.AddCell(MakeCell("Lab Technician", boldFont));
        //extraInfo.AddCell(MakeCell(row["P_LAB_TECHNICIAN"].ToString(), valueFont));

        //doc.Add(extraInfo);

        doc.Close();
        MessageBox.Show("PDF created successfully!\n" + outputPath,
                 "PATIENT",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Information);
        //System.Diagnostics.Process.Start(outputPath);

        if (File.Exists(outputPath))
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = outputPath,
                UseShellExecute = true
            });
        }
        else
        {
            MessageBox.Show("File not found: " + outputPath);
        }


        //doc.Close(); // make sure this flushes and closes the PDF properly

        //if (File.Exists(outputPath))
        //{
        //    MessageBox.Show("PDF created successfully!\nOpening: " + outputPath,
        //                    "PATIENT",
        //                    MessageBoxButtons.OK,
        //                    MessageBoxIcon.Information);

        //    try
        //    {
        //        // Try via Explorer to ensure default handler is used
        //        Process.Start("explorer.exe", "\"" + outputPath + "\"");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Failed to open PDF:\n" + ex.Message);
        //    }
        //}
        //else
        //{
        //    MessageBox.Show("File not found: " + outputPath);
        //}

    }


}
