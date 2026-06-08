using System;
using System.Collections;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024EF RID: 9455
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWorkflowModificationCollection : SPBaseCollection
	{
		// Token: 0x06017245 RID: 94789 RVA: 0x008D5B5C File Offset: 0x008D3D5C
		internal SPWorkflowModificationCollection(SPWorkflow workflow)
		{
			this.m_workflow = workflow;
		}

		// Token: 0x06017246 RID: 94790 RVA: 0x008D5B6C File Offset: 0x008D3D6C
		private void EnsureInit()
		{
			if (this.m_modTable != null)
			{
				return;
			}
			this.m_modTable = new Hashtable();
			if (this.m_workflow == null)
			{
				return;
			}
			string modificationXml = this.m_workflow.ModificationXml;
			if (string.IsNullOrEmpty(modificationXml))
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(modificationXml);
			foreach (object obj in xmlDocument.SelectNodes("/Mods/Mod"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				Guid guid = new Guid(xmlNode.SelectSingleNode("SubId").InnerText);
				Guid guid2 = new Guid(xmlNode.SelectSingleNode("Id").InnerText);
				Guid guid3 = Guid.Empty;
				XmlNode xmlNode2 = xmlNode.SelectSingleNode("TemplateId");
				if (xmlNode2 != null)
				{
					guid3 = new Guid(xmlNode2.InnerText);
				}
				else
				{
					guid3 = guid2;
				}
				string text = string.Empty;
				XmlNode xmlNode3 = xmlNode.SelectSingleNode("Data");
				if (xmlNode3 != null)
				{
					text = xmlNode3.InnerText;
				}
				string text2 = string.Empty;
				XmlNode xmlNode4 = xmlNode.SelectSingleNode("FormatData");
				if (xmlNode4 != null)
				{
					text2 = xmlNode4.InnerText;
				}
				this.AddOrUpdate(new SPWorkflowModification(guid, guid2, guid3, text, text2));
			}
			this.m_fDirty = false;
		}

		// Token: 0x06017247 RID: 94791 RVA: 0x008D5CC8 File Offset: 0x008D3EC8
		internal void AddOrUpdate(SPWorkflowModification mod)
		{
			this.EnsureInit();
			SPWorkflowModification spworkflowModification = (SPWorkflowModification)this.m_modTable[mod.Id];
			this.m_fDirty = this.m_fDirty || spworkflowModification == null || spworkflowModification.SubscriptionId != mod.SubscriptionId || spworkflowModification.Id != mod.Id || spworkflowModification.ContextData != mod.ContextData;
			this.m_modTable[mod.Id] = mod;
		}

		// Token: 0x06017248 RID: 94792 RVA: 0x008D5D5C File Offset: 0x008D3F5C
		internal bool DeleteInternal(Guid subscriptionId)
		{
			this.EnsureInit();
			SPWorkflowModification spworkflowModification = null;
			foreach (object obj in this.m_modTable.Values)
			{
				SPWorkflowModification spworkflowModification2 = (SPWorkflowModification)obj;
				if (spworkflowModification2.SubscriptionId == subscriptionId)
				{
					spworkflowModification = spworkflowModification2;
					break;
				}
			}
			if (spworkflowModification != null)
			{
				this.m_modTable.Remove(spworkflowModification.Id);
			}
			this.m_fDirty = this.m_fDirty || spworkflowModification != null;
			return spworkflowModification != null;
		}

		// Token: 0x17006E98 RID: 28312
		// (get) Token: 0x06017249 RID: 94793 RVA: 0x008D5E08 File Offset: 0x008D4008
		internal string Xml
		{
			get
			{
				if (!this.m_fDirty)
				{
					return this.m_workflow.ModificationXml;
				}
				this.EnsureInit();
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<Mods>");
				foreach (object obj in this)
				{
					SPWorkflowModification spworkflowModification = (SPWorkflowModification)obj;
					stringBuilder.Append(spworkflowModification.Xml);
				}
				stringBuilder.Append("</Mods>");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17006E99 RID: 28313
		public SPWorkflowModification this[int index]
		{
			get
			{
				this.EnsureInit();
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				IDictionaryEnumerator enumerator = this.m_modTable.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (index == 0)
					{
						return (SPWorkflowModification)enumerator.Value;
					}
					index--;
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17006E9A RID: 28314
		public SPWorkflowModification this[Guid id]
		{
			get
			{
				this.EnsureInit();
				return (SPWorkflowModification)this.m_modTable[id];
			}
		}

		// Token: 0x17006E9B RID: 28315
		// (get) Token: 0x0601724C RID: 94796 RVA: 0x008D5F13 File Offset: 0x008D4113
		internal override bool IsDirty
		{
			get
			{
				return this.m_fDirty;
			}
		}

		// Token: 0x17006E9C RID: 28316
		// (get) Token: 0x0601724D RID: 94797 RVA: 0x008D5F1B File Offset: 0x008D411B
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureInit();
				return this.m_modTable.Values.Count;
			}
		}

		// Token: 0x0601724E RID: 94798 RVA: 0x008D5F33 File Offset: 0x008D4133
		internal override void Undirty()
		{
			this.m_fDirty = false;
		}

		// Token: 0x0601724F RID: 94799 RVA: 0x008D5F3C File Offset: 0x008D413C
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x0400EFDA RID: 61402
		private SPWorkflow m_workflow;

		// Token: 0x0400EFDB RID: 61403
		private Hashtable m_modTable;

		// Token: 0x0400EFDC RID: 61404
		private bool m_fDirty;
	}
}
