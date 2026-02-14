using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public partial class OilPaintEditor
    : System.Web.UI.UserControl
{
    string folder = "~/EditedImages/";
    string lastImagePath = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Directory.Exists(Server.MapPath(folder)))
            Directory.CreateDirectory(Server.MapPath(folder));
    }

    Bitmap GetBitmap()
    {
        if (!fileUpload.HasFile)
        {
            lblMsg.Text = "Upload image first!";
            return null;
        }

        return new Bitmap(fileUpload.FileContent);
    }

    int Strength()
    {
        int s = 5;
        int.TryParse(txtStrength.Text, out s);
        return Math.Max(1, Math.Min(20, s));
    }

    // 🎨 OIL PAINT
    protected void btnOil_Click(object sender, EventArgs e)
    {
        Bitmap bmp = GetBitmap();
        if (bmp == null) return;

        int s = Strength();

        for (int x = 0; x < bmp.Width; x++)
        {
            for (int y = 0; y < bmp.Height; y++)
            {
                Color c = bmp.GetPixel(x, y);

                int r = (c.R / s) * s;
                int g = (c.G / s) * s;
                int b = (c.B / s) * s;

                bmp.SetPixel(x, y,
                    Color.FromArgb(r, g, b));
            }
        }

        Show(bmp);
    }

    // ✏️ PENCIL SKETCH
    protected void btnSketch_Click(object sender, EventArgs e)
    {
        Bitmap bmp = GetBitmap();
        if (bmp == null) return;

        for (int x = 0; x < bmp.Width; x++)
        {
            for (int y = 0; y < bmp.Height; y++)
            {
                Color c = bmp.GetPixel(x, y);
                int g = (c.R + c.G + c.B) / 3;

                bmp.SetPixel(x, y,
                    Color.FromArgb(g, g, g));
            }
        }

        Show(bmp);
    }

    // 🧸 CARTOON
    protected void btnCartoon_Click(object sender, EventArgs e)
    {
        Bitmap bmp = GetBitmap();
        if (bmp == null) return;

        for (int x = 0; x < bmp.Width; x++)
        {
            for (int y = 0; y < bmp.Height; y++)
            {
                Color c = bmp.GetPixel(x, y);

                int r = (c.R / 64) * 64;
                int g = (c.G / 64) * 64;
                int b = (c.B / 64) * 64;

                bmp.SetPixel(x, y,
                    Color.FromArgb(r, g, b));
            }
        }

        Show(bmp);
    }

    // 🌫️ BLUR
    protected void btnBlur_Click(object sender, EventArgs e)
    {
        Bitmap bmp = GetBitmap();
        if (bmp == null) return;

        Bitmap blur =
            new Bitmap(bmp.Width, bmp.Height);

        for (int x = 1; x < bmp.Width - 1; x++)
        {
            for (int y = 1; y < bmp.Height - 1; y++)
            {
                Color c1 = bmp.GetPixel(x - 1, y);
                Color c2 = bmp.GetPixel(x + 1, y);
                Color c3 = bmp.GetPixel(x, y - 1);
                Color c4 = bmp.GetPixel(x, y + 1);

                int r = (c1.R + c2.R +
                         c3.R + c4.R) / 4;

                int g = (c1.G + c2.G +
                         c3.G + c4.G) / 4;

                int b = (c1.B + c2.B +
                         c3.B + c4.B) / 4;

                blur.SetPixel(x, y,
                    Color.FromArgb(r, g, b));
            }
        }

        Show(blur);
    }

    // 🧼 BG REMOVE + USER BG
    protected void btnBg_Click(object sender, EventArgs e)
    {
        Bitmap bmp = GetBitmap();
        if (bmp == null) return;

        Color newBg =
            Color.FromName(
                ddlBgColor.SelectedValue);

        for (int x = 0; x < bmp.Width; x++)
        {
            for (int y = 0; y < bmp.Height; y++)
            {
                Color c = bmp.GetPixel(x, y);

                if (c.R > 200 &&
                    c.G > 200 &&
                    c.B > 200)
                {
                    bmp.SetPixel(x, y, newBg);
                }
            }
        }

        Show(bmp);
    }

    // SHOW PREVIEW
    void Show(Bitmap bmp)
    {
        string path =
            folder + Guid.NewGuid() + ".png";

        string full =
            Server.MapPath(path);

        bmp.Save(full, ImageFormat.Png);

        imgPreview.ImageUrl = path;

        lastImagePath = full;

        lblMsg.Text = "Effect Applied ✔";
    }

    // 💾 SAVE BUTTON
    protected void btnSave_Click(
        object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(lastImagePath))
        {
            lblSave.Text =
                "Apply effect first!";
            return;
        }

        string saveFolder =
            Server.MapPath("~/SavedImages/");

        if (!Directory.Exists(saveFolder))
            Directory.CreateDirectory(saveFolder);

        string newPath =
            saveFolder +
            "Saved_" +
            DateTime.Now.Ticks +
            ".png";

        File.Copy(lastImagePath, newPath);

        lblSave.Text =
            "Image Saved Successfully ✔";
    }
}
