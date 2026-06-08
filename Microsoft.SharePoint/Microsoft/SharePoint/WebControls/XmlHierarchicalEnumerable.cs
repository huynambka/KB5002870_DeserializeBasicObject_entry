using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Xml;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003034 RID: 12340
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class XmlHierarchicalEnumerable : IHierarchicalEnumerable, IEnumerable
	{
		// Token: 0x0601DE2D RID: 122413 RVA: 0x00A515DF File Offset: 0x00A4F7DF
		internal XmlHierarchicalEnumerable(XmlNodeList nodeList)
		{
			this._nodeList = nodeList;
		}

		// Token: 0x170099A6 RID: 39334
		// (get) Token: 0x0601DE2E RID: 122414 RVA: 0x00A515EE File Offset: 0x00A4F7EE
		// (set) Token: 0x0601DE2F RID: 122415 RVA: 0x00A515F6 File Offset: 0x00A4F7F6
		internal string Path
		{
			get
			{
				return this._path;
			}
			set
			{
				this._path = value;
			}
		}

		// Token: 0x0601DE30 RID: 122416 RVA: 0x00A51770 File Offset: 0x00A4F970
		IEnumerator IEnumerable.GetEnumerator()
		{
			foreach (object obj in this._nodeList)
			{
				XmlNode node = (XmlNode)obj;
				if (node.NodeType == XmlNodeType.Element || node.NodeType == XmlNodeType.CDATA)
				{
					yield return new XmlHierarchyData(this, node);
				}
			}
			yield break;
		}

		// Token: 0x0601DE31 RID: 122417 RVA: 0x00A5178C File Offset: 0x00A4F98C
		IHierarchyData IHierarchicalEnumerable.GetHierarchyData(object enumeratedItem)
		{
			return (IHierarchyData)enumeratedItem;
		}

		// Token: 0x0401901C RID: 102428
		private string _path;

		// Token: 0x0401901D RID: 102429
		private XmlNodeList _nodeList;
	}
}
