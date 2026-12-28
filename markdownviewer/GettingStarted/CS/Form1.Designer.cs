using System.Drawing;

namespace GettingStarted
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
            markdownViewer.Style.ParagraphStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.LinkStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.InlineQuoteStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.CodeBlockStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.BlockQuoteStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.ListStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.TableStyle.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 11, System.Drawing.FontStyle.Regular);
            markdownViewer.Style.H1Style.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 24, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H2Style.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 22, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H3Style.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 20, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H4Style.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 18, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H5Style.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 16, System.Drawing.FontStyle.Bold);
            markdownViewer.Style.H6Style.Font = new System.Drawing.Font(SystemFonts.MessageBoxFont.FontFamily, 14, System.Drawing.FontStyle.Bold);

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
            this.Text = "Getting Started";
            this.ResumeLayout(false);
        }

        private Syncfusion.WinForms.MarkdownViewer.SfMarkdownViewer markdownViewer;
    }
}
