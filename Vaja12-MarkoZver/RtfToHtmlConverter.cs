using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

public static class RtfToHtmlConverter
{
    public static string ConvertRtfToHtml(string rtf)
    {
        using (RichTextBox rtb = new RichTextBox())
        {
            rtb.Rtf = rtf;

            // Build HTML
            StringBuilder html = new StringBuilder();
            html.Append("<html><body style='font-family:Segoe UI; font-size:12pt;'>");

            int length = rtb.TextLength;
            for (int i = 0; i < length; i++)
            {
                rtb.Select(i, 1);
                string ch = rtb.SelectedText;

                if (ch == "\n")
                {
                    html.Append("<br/>");
                    continue;
                }

                Font f = rtb.SelectionFont ?? rtb.Font;
                Color fg = rtb.SelectionColor;
                Color bg = rtb.SelectionBackColor;

                string style = $"color:{ToCssColor(fg)};" +
                               $"background-color:{ToCssColor(bg)};" +
                               $"font-family:'{f.FontFamily.Name}';" +
                               $"font-size:{f.SizeInPoints}pt;";

                if (f.Bold)
                    style += "font-weight:bold;";
                if (f.Italic)
                    style += "font-style:italic;";
                if (f.Underline)
                    style += "text-decoration:underline;";

                switch (rtb.SelectionAlignment)
                {
                    case HorizontalAlignment.Center:
                        style += "text-align:center; display:block;";
                        break;
                    case HorizontalAlignment.Right:
                        style += "text-align:right; display:block;";
                        break;
                    default:
                        style += "text-align:left; display:block;";
                        break;
                }

                string esc = System.Net.WebUtility.HtmlEncode(ch);
                html.Append($"<span style=\"{style}\">{esc}</span>");
            }

            // Append any embedded images
            html.Append(ExtractImagesAsHtml(rtf));

            html.Append("</body></html>");
            return html.ToString();
        }
    }

    private static string ToCssColor(Color c)
    {
        return $"#{c.R:x2}{c.G:x2}{c.B:x2}";
    }

    // --- Extract embedded images from RTF and return <img> HTML tags ---
    private static string ExtractImagesAsHtml(string rtf)
    {
        StringBuilder htmlImages = new StringBuilder();

        // Regex for \pict blocks
        Regex pictRegex = new Regex(@"\{\\pict[^\}]*?\}", RegexOptions.Singleline);
        MatchCollection matches = pictRegex.Matches(rtf);

        foreach (Match match in matches)
        {
            string pictBlock = match.Value;

            // Detect format
            string format = "png";
            if (pictBlock.Contains("\\jpegblip")) format = "jpeg";
            else if (pictBlock.Contains("\\pngblip")) format = "png";
            else if (pictBlock.Contains("\\dibitmap")) format = "bmp";

            // Extract hex data
            Match hexDataMatch = Regex.Match(pictBlock, @"([0-9A-Fa-f]+)[\}\s]*$");
            if (!hexDataMatch.Success) continue;

            string hex = hexDataMatch.Groups[1].Value;
            byte[] imgBytes = HexToBytes(hex);

            string base64 = Convert.ToBase64String(imgBytes);
            string imgTag = $"<br><img src='data:image/{format};base64,{base64}' style='max-width:90%; height:auto;'><br>";
            htmlImages.Append(imgTag);
        }

        return htmlImages.ToString();
    }

    private static byte[] HexToBytes(string hex)
    {
        using (MemoryStream ms = new MemoryStream())
        {
            for (int i = 0; i < hex.Length; i += 2)
            {
                if (i + 1 >= hex.Length) break;
                ms.WriteByte(Convert.ToByte(hex.Substring(i, 2), 16));
            }
            return ms.ToArray();
        }
    }
}
