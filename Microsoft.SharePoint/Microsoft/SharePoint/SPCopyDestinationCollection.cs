using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200132C RID: 4908
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPCopyDestinationCollection : SPBaseCollection
	{
		// Token: 0x0600C457 RID: 50263 RVA: 0x004F424F File Offset: 0x004F244F
		internal SPCopyDestinationCollection(SPListItem item)
		{
			this.Init(item);
		}

		// Token: 0x0600C458 RID: 50264 RVA: 0x004F4260 File Offset: 0x004F2460
		private void Init(SPListItem item)
		{
			this.m_file = item.File;
			if (this.m_file == null || !this.m_file.Exists)
			{
				throw new ArgumentException();
			}
			this.m_item = item;
			this.m_dirty = false;
			this.m_locs = new ArrayList();
			SPWeb parentWeb = this.m_item.ListItems.List.ParentWeb;
			SPRequest request = parentWeb.Request;
			string versionIndependentProp = request.GetVersionIndependentProp(parentWeb.Url, this.m_item.ListItems.List.InternalName, this.m_file.ServerRelativeUrl, "vti_copydestinations", out this.m_version);
			this.UnpackDests(versionIndependentProp);
		}

		// Token: 0x0600C459 RID: 50265 RVA: 0x004F430C File Offset: 0x004F250C
		internal uint Update()
		{
			SPWeb parentWeb = this.m_item.ListItems.List.ParentWeb;
			SPRequest request = parentWeb.Request;
			if (this.IsDirty)
			{
				string[] array = new string[2];
				string[] array2 = new string[2];
				array[0] = "vti_copydestinations";
				array2[0] = this.PackDests();
				array[1] = "vti_HasCopyDests";
				array2[1] = ((this.CountUpdateDests == 0U) ? "0" : "1");
				object obj = array;
				object obj2 = array2;
				request.SetVersionIndependentPropsAdditive(parentWeb.Url, this.m_item.ListItems.List.InternalName, this.m_file.ServerRelativeUrl, this.m_item.ID, ref obj, ref obj2, ref this.m_version);
			}
			this.m_dirty = false;
			return this.m_version;
		}

		// Token: 0x17003AF4 RID: 15092
		public SPCopyDestination this[int index]
		{
			get
			{
				if (index >= this.m_locs.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return (SPCopyDestination)this.m_locs[index];
			}
		}

		// Token: 0x0600C45B RID: 50267 RVA: 0x004F43FA File Offset: 0x004F25FA
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x17003AF5 RID: 15093
		// (get) Token: 0x0600C45C RID: 50268 RVA: 0x004F4403 File Offset: 0x004F2603
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_locs.Count;
			}
		}

		// Token: 0x17003AF6 RID: 15094
		// (get) Token: 0x0600C45D RID: 50269 RVA: 0x004F4410 File Offset: 0x004F2610
		internal uint CountUpdateDests
		{
			get
			{
				uint num = 0U;
				foreach (object obj in this.m_locs)
				{
					SPCopyDestination spcopyDestination = (SPCopyDestination)obj;
					if (spcopyDestination.Type == SPCopyDestinationType.Update)
					{
						num += 1U;
					}
				}
				return num;
			}
		}

		// Token: 0x0600C45E RID: 50270 RVA: 0x004F4474 File Offset: 0x004F2674
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
		public SPCopyDestination Add(string url, SPCopyDestinationType type, string comment)
		{
			SPWeb web = this.m_item.ParentList.Lists.Web;
			SPCopyDestination spcopyDestination = new SPCopyDestination(this, url, Guid.NewGuid(), type, comment, web.CurrentUser.ID, web.CurrentUser.ID);
			this.AddInternal(spcopyDestination);
			return spcopyDestination;
		}

		// Token: 0x0600C45F RID: 50271 RVA: 0x004F44C4 File Offset: 0x004F26C4
		internal void AddInternal(SPCopyDestination dest)
		{
			this.m_locs.Add(dest);
			this.MakeDirty();
		}

		// Token: 0x0600C460 RID: 50272 RVA: 0x004F44D9 File Offset: 0x004F26D9
		public void Remove(int index)
		{
			this.m_locs.RemoveAt(index);
			this.MakeDirty();
		}

		// Token: 0x0600C461 RID: 50273 RVA: 0x004F44F0 File Offset: 0x004F26F0
		public void Remove(Guid id)
		{
			SPCopyDestination spcopyDestination = null;
			foreach (object obj in this.m_locs)
			{
				SPCopyDestination spcopyDestination2 = (SPCopyDestination)obj;
				if (spcopyDestination2.Id == id)
				{
					spcopyDestination = spcopyDestination2;
					break;
				}
			}
			if (spcopyDestination != null)
			{
				this.m_locs.Remove(spcopyDestination);
				this.MakeDirty();
			}
		}

		// Token: 0x17003AF7 RID: 15095
		// (get) Token: 0x0600C462 RID: 50274 RVA: 0x004F456C File Offset: 0x004F276C
		internal override bool IsDirty
		{
			get
			{
				return this.m_dirty;
			}
		}

		// Token: 0x0600C463 RID: 50275 RVA: 0x004F4574 File Offset: 0x004F2774
		internal override void Undirty()
		{
			this.m_dirty = false;
		}

		// Token: 0x0600C464 RID: 50276 RVA: 0x004F457D File Offset: 0x004F277D
		internal void MakeDirty()
		{
			this.m_dirty = true;
		}

		// Token: 0x17003AF8 RID: 15096
		// (get) Token: 0x0600C465 RID: 50277 RVA: 0x004F4586 File Offset: 0x004F2786
		internal SPListItem ParentListItem
		{
			get
			{
				return this.m_item;
			}
		}

		// Token: 0x0600C466 RID: 50278 RVA: 0x004F4590 File Offset: 0x004F2790
		internal string PackDests()
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "CopyDestinations", "");
			xmlDocument.AppendChild(xmlNode);
			foreach (object obj in this.m_locs)
			{
				SPCopyDestination spcopyDestination = (SPCopyDestination)obj;
				XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "CopyDestination", "");
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Url");
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Id");
				XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("Type");
				XmlAttribute xmlAttribute4 = xmlDocument.CreateAttribute("Comment");
				XmlAttribute xmlAttribute5 = xmlDocument.CreateAttribute("CreatedBy");
				XmlAttribute xmlAttribute6 = xmlDocument.CreateAttribute("ModifiedBy");
				xmlAttribute.Value = spcopyDestination.Url;
				xmlAttribute2.Value = spcopyDestination.Id.ToString();
				string text;
				if (spcopyDestination.Type == SPCopyDestinationType.Update)
				{
					text = "Update";
				}
				else if (spcopyDestination.Type == SPCopyDestinationType.NoUpdate)
				{
					text = "NoUpdate";
				}
				else
				{
					text = "Ignore";
				}
				xmlAttribute3.Value = text;
				xmlAttribute4.Value = spcopyDestination.Comment;
				xmlAttribute5.Value = spcopyDestination.CreatedBy.ToString(CultureInfo.InvariantCulture);
				xmlAttribute6.Value = spcopyDestination.ModifiedBy.ToString(CultureInfo.InvariantCulture);
				xmlNode2.Attributes.Append(xmlAttribute);
				xmlNode2.Attributes.Append(xmlAttribute2);
				xmlNode2.Attributes.Append(xmlAttribute3);
				xmlNode2.Attributes.Append(xmlAttribute4);
				xmlNode2.Attributes.Append(xmlAttribute5);
				xmlNode2.Attributes.Append(xmlAttribute6);
				xmlNode.AppendChild(xmlNode2);
			}
			return xmlDocument.OuterXml;
		}

		// Token: 0x0600C467 RID: 50279 RVA: 0x004F4784 File Offset: 0x004F2984
		private void UnpackDests(string xml)
		{
			if (xml.Length == 0)
			{
				return;
			}
			try
			{
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xml)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				try
				{
					XmlNode xmlNode = xmlDocument["CopyDestinations"];
					foreach (object obj in xmlNode.ChildNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						string value = xmlNode2.Attributes["Url"].Value;
						Guid guid = new Guid(xmlNode2.Attributes["Id"].Value);
						string value2 = xmlNode2.Attributes["Type"].Value;
						SPCopyDestinationType spcopyDestinationType;
						if (value2 == "Update")
						{
							spcopyDestinationType = SPCopyDestinationType.Update;
						}
						else if (value2 == "NoUpdate")
						{
							spcopyDestinationType = SPCopyDestinationType.NoUpdate;
						}
						else
						{
							spcopyDestinationType = SPCopyDestinationType.Ignore;
						}
						string value3 = xmlNode2.Attributes["Comment"].Value;
						int num = Convert.ToInt32(xmlNode2.Attributes["CreatedBy"].Value, CultureInfo.InvariantCulture);
						int num2 = Convert.ToInt32(xmlNode2.Attributes["ModifiedBy"].Value, CultureInfo.InvariantCulture);
						this.AddInternal(new SPCopyDestination(this, value, guid, spcopyDestinationType, value3, num, num2));
					}
				}
				catch (Exception)
				{
					throw new SPException(SPResource.GetString("CopyDestinationPropertyCorrupted", new object[0]));
				}
			}
			catch (Exception)
			{
				throw new SPException(SPResource.GetString("CopyDestinationPropertyCorrupted", new object[0]));
			}
		}

		// Token: 0x0600C468 RID: 50280 RVA: 0x004F4990 File Offset: 0x004F2B90
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
		public void CopyTo(SPCopyDestination[] array, int index)
		{
			((ICollection)this).CopyTo(array, index);
		}

		// Token: 0x04007319 RID: 29465
		private const string URL = "Url";

		// Token: 0x0400731A RID: 29466
		private const string ID = "Id";

		// Token: 0x0400731B RID: 29467
		private const string TYPE = "Type";

		// Token: 0x0400731C RID: 29468
		private const string COMMENT = "Comment";

		// Token: 0x0400731D RID: 29469
		private const string CREATED_BY = "CreatedBy";

		// Token: 0x0400731E RID: 29470
		private const string MODIFIED_BY = "ModifiedBy";

		// Token: 0x0400731F RID: 29471
		private const string COPY_DESTINATION = "CopyDestination";

		// Token: 0x04007320 RID: 29472
		private const string COPY_DESTINATIONS = "CopyDestinations";

		// Token: 0x04007321 RID: 29473
		private const string UPDATE = "Update";

		// Token: 0x04007322 RID: 29474
		private const string NO_UPDATE = "NoUpdate";

		// Token: 0x04007323 RID: 29475
		private const string IGNORE = "Ignore";

		// Token: 0x04007324 RID: 29476
		private SPListItem m_item;

		// Token: 0x04007325 RID: 29477
		private SPFile m_file;

		// Token: 0x04007326 RID: 29478
		private bool m_dirty;

		// Token: 0x04007327 RID: 29479
		private uint m_version;

		// Token: 0x04007328 RID: 29480
		private ArrayList m_locs;
	}
}
