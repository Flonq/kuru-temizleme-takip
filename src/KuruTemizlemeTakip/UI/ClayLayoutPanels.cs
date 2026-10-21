namespace KuruTemizlemeTakip.UI;

public class ClayTableLayoutPanel : TableLayoutPanel
{
    public ClayTableLayoutPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);
}

public class ClayFlowLayoutPanel : FlowLayoutPanel
{
    public ClayFlowLayoutPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e) => ClayTheme.PaintBackground(this, e.Graphics);
}
