using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common.Utils;

public class BiDiTreeView : TreeView
{
	private static uint savedState;

	public BiDiTreeView()
	{
		base.DrawMode = TreeViewDrawMode.OwnerDrawText;
	}

	protected override void OnDrawNode(DrawTreeNodeEventArgs e)
	{
		base.OnDrawNode(e);
		TreeNodeStates treeNodeStates = e.State;
		TreeNode node = e.Node;
		Rectangle bounds = e.Bounds;
		Graphics graphics = e.Graphics;
		IntPtr hdc = graphics.GetHdc();
		uint layout = NativeMethods.GetLayout(hdc);
		Graphics graphics2 = Graphics.FromHdc(hdc);
		graphics.ReleaseHdc(hdc);
		if (RightToLeftLayout)
		{
			graphics2.Transform = new Matrix(-1f, 0f, 0f, 1f, base.ClientSize.Width, 0f);
		}
		bounds = new Rectangle(bounds.X + 1, bounds.Y, bounds.Width, bounds.Height);
		Font font = ((node.NodeFont != null) ? node.NodeFont : node.TreeView.Font);
		Color foreColor = (((treeNodeStates & TreeNodeStates.Selected) == TreeNodeStates.Selected && node.TreeView.Focused) ? SystemColors.HighlightText : ((node.ForeColor != Color.Empty) ? node.ForeColor : node.TreeView.ForeColor));
		TextFormatFlags textFormatFlags = TextFormatFlags.Default;
		textFormatFlags = ((BiDiUtils.GetStringBiDiCategory(e.Node.Text) != BiDiUtils.Category.RTL) ? (textFormatFlags & ~TextFormatFlags.RightToLeft) : (textFormatFlags | TextFormatFlags.RightToLeft));
		if (layout == 1)
		{
			textFormatFlags ^= TextFormatFlags.RightToLeft;
		}
		textFormatFlags |= TextFormatFlags.NoPrefix;
		textFormatFlags |= TextFormatFlags.PreserveGraphicsClipping;
		textFormatFlags |= TextFormatFlags.VerticalCenter;
		textFormatFlags |= TextFormatFlags.SingleLine;
		if ((treeNodeStates & TreeNodeStates.Selected) == TreeNodeStates.Selected)
		{
			graphics2.FillRectangle(SystemBrushes.Highlight, bounds);
			ControlPaint.DrawFocusRectangle(graphics2, bounds, foreColor, SystemColors.Highlight);
			TextRenderer.DrawText(graphics, e.Node.Text, font, bounds, foreColor, textFormatFlags);
		}
		else
		{
			using (SolidBrush brush = new SolidBrush((node.BackColor != Color.Empty) ? node.BackColor : node.TreeView.BackColor))
			{
				graphics2.FillRectangle(brush, bounds);
			}
			TextRenderer.DrawText(graphics, e.Node.Text, font, bounds, foreColor, textFormatFlags);
		}
		graphics2.Dispose();
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 8270)
		{
			switch (((NativeMethods.NMHDR)m.GetLParam(typeof(NativeMethods.NMHDR))).code)
			{
			case 4294966766u:
			case 4294966776u:
			{
				base.WndProc(ref m);
				if (!(m.LParam != IntPtr.Zero))
				{
					return;
				}
				NativeMethods.NMTTDISPINFO nMTTDISPINFO = (NativeMethods.NMTTDISPINFO)m.GetLParam(typeof(NativeMethods.NMTTDISPINFO));
				string text = Marshal.PtrToStringAuto(nMTTDISPINFO.lpszText);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				nMTTDISPINFO.uFlags &= 4294967291u;
				switch (BiDiUtils.GetStringBiDiCategory(text))
				{
				case BiDiUtils.Category.Neutral:
					if (RightToLeft != RightToLeft.Yes)
					{
						break;
					}
					goto case BiDiUtils.Category.RTL;
				case BiDiUtils.Category.RTL:
					nMTTDISPINFO.uFlags |= 4u;
					Marshal.StructureToPtr(nMTTDISPINFO, m.LParam, fDeleteOld: false);
					break;
				}
				return;
			}
			case 4294967284u:
			{
				NativeMethods.NMTVCUSTOMDRAW nMTVCUSTOMDRAW = (NativeMethods.NMTVCUSTOMDRAW)m.GetLParam(typeof(NativeMethods.NMTVCUSTOMDRAW));
				if (nMTVCUSTOMDRAW.nmcd.dwDrawStage == 65537 && base.DrawMode == TreeViewDrawMode.OwnerDrawText)
				{
					nMTVCUSTOMDRAW.clrTextBk = NativeMethods.FromRGB(BackColor.B, BackColor.G, BackColor.B);
					nMTVCUSTOMDRAW.clrText = nMTVCUSTOMDRAW.clrTextBk;
					savedState = nMTVCUSTOMDRAW.nmcd.uItemState;
					nMTVCUSTOMDRAW.nmcd.uItemState &= 4294967270u;
					Marshal.StructureToPtr(nMTVCUSTOMDRAW, m.LParam, fDeleteOld: false);
					m.Result = (IntPtr)18L;
					return;
				}
				if (nMTVCUSTOMDRAW.nmcd.dwDrawStage == 65538 && base.DrawMode == TreeViewDrawMode.OwnerDrawText)
				{
					nMTVCUSTOMDRAW.nmcd.uItemState = savedState;
					Marshal.StructureToPtr(nMTVCUSTOMDRAW, m.LParam, fDeleteOld: false);
				}
				break;
			}
			}
		}
		base.WndProc(ref m);
	}
}
