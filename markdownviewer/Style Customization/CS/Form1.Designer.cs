using System.Drawing;

namespace StyleCustomization
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();
            this.markdownViewer = new Syncfusion.WinForms.MarkdownViewer.SfMarkdownViewer();
            this.markdownViewer.Dock = System.Windows.Forms.DockStyle.Fill; 
            this.markdownViewer.Style = new Syncfusion.WinForms.MarkdownViewer.MarkdownStyle();
            this.markdownViewer.Style.InlineQuoteStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.InlineQuoteStyle.BackColor = Color.Blue;
            this.markdownViewer.Style.ParagraphStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H1Style.ForeColor = Color.ForestGreen;
            this.markdownViewer.Style.H2Style.ForeColor = Color.CadetBlue;
            this.markdownViewer.Style.H3Style.ForeColor = Color.CadetBlue;
            this.markdownViewer.Style.H4Style.ForeColor = Color.CadetBlue;
            this.markdownViewer.Style.H5Style.ForeColor = Color.CadetBlue;
            this.markdownViewer.Style.H6Style.ForeColor = Color.CadetBlue;
            this.markdownViewer.Style.LinkStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.ListStyle.ForeColor = Color.Brown;
            this.markdownViewer.Style.ListStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Italic, GraphicsUnit.Pixel);
            this.markdownViewer.Style.TableStyle.HeaderStyle.ForeColor = Color.DarkKhaki;
            this.markdownViewer.Style.TableStyle.HeaderStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.TableStyle.ContentStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.CodeBlockStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.BlockQuoteStyle.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 11F, FontStyle.Regular, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H1Style.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 24F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H2Style.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 22F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H3Style.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 20F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H4Style.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H5Style.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.markdownViewer.Style.H6Style.Font = new Font(SystemFonts.MessageBoxFont.FontFamily, 14F, FontStyle.Bold, GraphicsUnit.Pixel);

#if !NETCORE
            markdownViewer.Source = @"..\..\..\..\..\Common\Data\MarkdownViewer\MarkdownViewer.md";
#else
            markdownViewer.Source = @"..\..\..\..\..\..\Common\Data\MarkdownViewer\MarkdownViewer.md";
#endif
            this.Controls.Add(this.markdownViewer);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Style Customization";
            this.ResumeLayout(false);
        }

        private Syncfusion.WinForms.MarkdownViewer.SfMarkdownViewer markdownViewer;
    }
}
