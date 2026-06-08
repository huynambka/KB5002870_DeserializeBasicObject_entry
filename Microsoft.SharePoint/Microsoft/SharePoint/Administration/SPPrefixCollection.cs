using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000980 RID: 2432
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPrefixCollection : SPBaseCollection, IEnumerable<SPPrefix>, IEnumerable
	{
		// Token: 0x06006498 RID: 25752 RVA: 0x002F6980 File Offset: 0x002F4B80
		public SPPrefixCollection()
		{
		}

		// Token: 0x06006499 RID: 25753 RVA: 0x002F6988 File Offset: 0x002F4B88
		internal SPPrefixCollection(SPWebApplication containingObject)
		{
			this.m_ContainingObject = containingObject;
			this.m_Prefixes = new List<SPPrefix>();
			this.AddInternal("", SPPrefixType.ExplicitInclusion);
			this.AddInternal(SPResource.GetString("DefaultInclusionName", new object[0]), SPPrefixType.WildcardInclusion);
			if (containingObject.Farm.InitializationSettings.IsEnabled)
			{
				string[] array = containingObject.Farm.InitializationSettings.GetValueOrDefault<string>("DefaultWebApplicationManagedPaths", string.Empty).Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					this.AddInternal(array[i], (SPPrefixType)Enum.Parse(typeof(SPPrefixType), array[++i]));
				}
			}
			if (!SPFarm.IsSPO && containingObject.SelfServiceCreationManagedPath == null)
			{
				containingObject.SelfServiceCreationManagedPath = SPResource.GetString("DefaultInclusionName", new object[0]);
			}
		}

		// Token: 0x0600649A RID: 25754 RVA: 0x002F6A6C File Offset: 0x002F4C6C
		internal SPPrefixCollection(SPWebService containingObject)
		{
			this.m_ContainingObject = containingObject;
			this.m_Prefixes = new List<SPPrefix>(2);
			this.AddInternal("", SPPrefixType.ExplicitInclusion);
			this.AddInternal(SPResource.GetString("DefaultInclusionName", new object[0]), SPPrefixType.WildcardInclusion);
			this.m_HostHeaderPrefixCollection = true;
			if (containingObject.Farm.InitializationSettings.IsEnabled)
			{
				string[] array = containingObject.Farm.InitializationSettings.GetValueOrDefault<string>("DefaultContentServiceManagedPaths", string.Empty).Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					this.AddInternal(array[i], (SPPrefixType)Enum.Parse(typeof(SPPrefixType), array[++i]));
				}
			}
			if (!SPFarm.IsSPO)
			{
				foreach (SPWebApplication spwebApplication in containingObject.WebApplications)
				{
					if (spwebApplication.SelfServiceCreationManagedPath == null)
					{
						spwebApplication.SelfServiceCreationManagedPath = SPResource.GetString("DefaultInclusionName", new object[0]);
					}
				}
			}
		}

		// Token: 0x17001C7F RID: 7295
		public SPPrefix this[int i]
		{
			get
			{
				return this.m_Prefixes[i];
			}
		}

		// Token: 0x17001C80 RID: 7296
		// (get) Token: 0x0600649C RID: 25756 RVA: 0x002F6BA2 File Offset: 0x002F4DA2
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_Prefixes.Count;
			}
		}

		// Token: 0x17001C81 RID: 7297
		// (get) Token: 0x0600649D RID: 25757 RVA: 0x002F6BAF File Offset: 0x002F4DAF
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001C82 RID: 7298
		// (get) Token: 0x0600649E RID: 25758 RVA: 0x002F6BB4 File Offset: 0x002F4DB4
		private SPPrefix[] SortedPrefixes
		{
			get
			{
				if (this.m_SortedPrefixes == null)
				{
					int count = this.m_Prefixes.Count;
					SortedList<string, SPPrefix> sortedList = new SortedList<string, SPPrefix>(count, new SPPrefixCollection.SPPrefixComparer());
					SPPrefix[] array = new SPPrefix[count];
					foreach (SPPrefix spprefix in this.m_Prefixes)
					{
						sortedList.Add(spprefix.Name, spprefix);
					}
					sortedList.Values.CopyTo(array, 0);
					this.m_SortedPrefixes = array;
				}
				return this.m_SortedPrefixes;
			}
		}

		// Token: 0x17001C83 RID: 7299
		// (get) Token: 0x0600649F RID: 25759 RVA: 0x002F6C50 File Offset: 0x002F4E50
		private Dictionary<string, SPPrefixType> PrefixHash
		{
			get
			{
				Dictionary<string, SPPrefixType> dictionary = this.m_PrefixHash;
				if (dictionary == null)
				{
					dictionary = new Dictionary<string, SPPrefixType>(StringComparer.InvariantCultureIgnoreCase);
					foreach (SPPrefix spprefix in this.m_Prefixes)
					{
						dictionary[spprefix.Name] = spprefix.PrefixType;
					}
					this.m_PrefixHash = dictionary;
				}
				return dictionary;
			}
		}

		// Token: 0x060064A0 RID: 25760 RVA: 0x002F6CCC File Offset: 0x002F4ECC
		public SPPrefix Add(string strPrefix, SPPrefixType type)
		{
			SPPrefix spprefix = this.AddInternal(strPrefix, type);
			if (type != SPPrefixType.Exclusion)
			{
				this.UpdateParent();
			}
			return spprefix;
		}

		// Token: 0x060064A1 RID: 25761 RVA: 0x002F6CED File Offset: 0x002F4EED
		public bool Contains(string strPrefix)
		{
			if (strPrefix == null)
			{
				return false;
			}
			strPrefix = this.NormalizePrefixName(strPrefix);
			return this.PrefixHash.ContainsKey(strPrefix);
		}

		// Token: 0x060064A2 RID: 25762 RVA: 0x002F6D0C File Offset: 0x002F4F0C
		public SPPrefix Lookup(string strPrefix)
		{
			string text = this.NormalizePrefixName(strPrefix);
			try
			{
				SPPrefixType spprefixType = this.PrefixHash[text];
				return new SPPrefix(strPrefix, spprefixType);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060064A3 RID: 25763 RVA: 0x002F6D50 File Offset: 0x002F4F50
		public void Delete(string strPrefix)
		{
			bool flag = false;
			strPrefix = this.NormalizePrefixName(strPrefix);
			if (this.m_HostHeaderPrefixCollection && string.Compare(strPrefix, string.Empty, true, CultureInfo.InvariantCulture) == 0)
			{
				throw new ArgumentOutOfRangeException(SPResource.GetString("CantRemoveRootFromHostHeaderPrefixes", new object[0]));
			}
			for (int i = 0; i < this.m_Prefixes.Count; i++)
			{
				SPPrefix spprefix = this.m_Prefixes[i];
				if (string.Compare(spprefix.Name, strPrefix, true, CultureInfo.InvariantCulture) == 0)
				{
					SPWebApplication spwebApplication = this.m_ContainingObject as SPWebApplication;
					ULS.SendTraceTag(929445752U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Removing the {0} site prefix with the path {1} from the {2}.", new object[]
					{
						spprefix.PrefixType.ToString(),
						strPrefix,
						(spwebApplication != null) ? ("web application " + spwebApplication.Name) : "global host header prefix collection"
					});
					this.m_Prefixes.RemoveAt(i);
					this.UpdateParent();
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060064A4 RID: 25764 RVA: 0x002F6E60 File Offset: 0x002F5060
		public void Delete(string[] strPrefixes)
		{
			for (int i = 0; i < strPrefixes.Length; i++)
			{
				strPrefixes[i] = this.NormalizePrefixName(strPrefixes[i]);
				if (this.m_HostHeaderPrefixCollection && string.Compare(strPrefixes[i], string.Empty, true, CultureInfo.InvariantCulture) == 0)
				{
					throw new ArgumentOutOfRangeException(SPResource.GetString("CantRemoveRootFromHostHeaderPrefixes", new object[0]));
				}
			}
			StringCollection stringCollection = new StringCollection();
			stringCollection.AddRange(strPrefixes);
			List<SPPrefix> list = new List<SPPrefix>();
			foreach (SPPrefix spprefix in this.m_Prefixes)
			{
				if (!stringCollection.Contains(spprefix.Name))
				{
					list.Add(spprefix);
				}
			}
			this.m_Prefixes = list;
			this.UpdateParent();
		}

		// Token: 0x060064A5 RID: 25765 RVA: 0x002F6F30 File Offset: 0x002F5130
		internal SPPrefixType GetPrefixType(string prefix)
		{
			if (!this.Contains(prefix))
			{
				throw new ArgumentOutOfRangeException();
			}
			return this.PrefixHash[prefix];
		}

		// Token: 0x060064A6 RID: 25766 RVA: 0x002F6F50 File Offset: 0x002F5150
		internal SPPrefix AddInternal(string strPrefix, SPPrefixType type)
		{
			SPWebApplication spwebApplication = this.m_ContainingObject as SPWebApplication;
			ULS.SendTraceTag(929445753U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Adding a new {0} site prefix with the path {1} to the {2}.", new object[]
			{
				type.ToString(),
				strPrefix,
				(spwebApplication != null) ? ("web application " + spwebApplication.Name) : "global host header prefix collection"
			});
			string text = strPrefix;
			int num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(strPrefix, false);
			if (num >= 0)
			{
				throw new ArgumentException(SPResource.GetString("PrefixContainsIllegalChar", new object[]
				{
					text,
					strPrefix[num]
				}));
			}
			strPrefix = this.NormalizePrefixName(strPrefix);
			if (strPrefix.Length > 55)
			{
				throw new ArgumentException(SPResource.GetString("PrefixLengthTooLong", new object[] { text }));
			}
			if (type == SPPrefixType.WildcardInclusion && SPGlobal.ContainReservedWebNames(strPrefix, true))
			{
				throw new ArgumentException(SPResource.GetString("ContainsReservedName", new object[] { text }));
			}
			if (this.Contains(strPrefix))
			{
				throw new ArgumentException(SPResource.GetString("CantAddDuplicatedPrefix", new object[] { text }));
			}
			SPPrefix spprefix = new SPPrefix(strPrefix, type);
			if (type != SPPrefixType.Exclusion)
			{
				this.m_Prefixes.Add(spprefix);
				this.m_PrefixHash[strPrefix] = type;
			}
			return spprefix;
		}

		// Token: 0x060064A7 RID: 25767 RVA: 0x002F70AC File Offset: 0x002F52AC
		private string NormalizePrefixName(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return str;
			}
			return str.ToLower(CultureInfo.InvariantCulture).Trim(new char[] { ' ', '*', '/' });
		}

		// Token: 0x060064A8 RID: 25768 RVA: 0x002F70EA File Offset: 0x002F52EA
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x060064A9 RID: 25769 RVA: 0x002F70F3 File Offset: 0x002F52F3
		internal override void Undirty()
		{
		}

		// Token: 0x060064AA RID: 25770 RVA: 0x002F70F5 File Offset: 0x002F52F5
		protected internal override void UpdateParent()
		{
			base.UpdateParent();
			this.m_SortedPrefixes = null;
			this.m_PrefixHash = null;
		}

		// Token: 0x060064AB RID: 25771 RVA: 0x002F710C File Offset: 0x002F530C
		internal bool ContainsWildCardInclusion(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				return false;
			}
			string text = this.NormalizePrefixName(url);
			foreach (SPPrefix spprefix in this.SortedPrefixes)
			{
				if (spprefix.PrefixType == SPPrefixType.WildcardInclusion && text.Equals(spprefix.Name, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060064AC RID: 25772 RVA: 0x002F7168 File Offset: 0x002F5368
		internal string FindSiteRoot(string serverRelativeRequestPath)
		{
			SPPrefix spprefix = null;
			return this.FindSiteRoot(serverRelativeRequestPath, out spprefix);
		}

		// Token: 0x060064AD RID: 25773 RVA: 0x002F7180 File Offset: 0x002F5380
		public string FindSiteRoot(string serverRelativeRequestPath, out SPPrefix matchedPrefix)
		{
			matchedPrefix = null;
			string text = null;
			string text2 = serverRelativeRequestPath.TrimStart(new char[] { '/' });
			SPPrefix[] sortedPrefixes = this.SortedPrefixes;
			foreach (SPPrefix spprefix in sortedPrefixes)
			{
				if (SPUtilityInternal.StsStartsWith(text2, spprefix.Name))
				{
					int length = spprefix.Name.Length;
					int num = length + 1;
					string text3;
					switch (spprefix.PrefixType)
					{
					case SPPrefixType.ExplicitInclusion:
						if ((serverRelativeRequestPath.Length < num + 1 || serverRelativeRequestPath[num] != '/') && length != 0)
						{
							text2 = text2.TrimEnd(new char[] { '/' });
							if (!string.Equals(text2, spprefix.Name, StringComparison.CurrentCultureIgnoreCase))
							{
								goto IL_0159;
							}
						}
						if (serverRelativeRequestPath.Length > length)
						{
							text = serverRelativeRequestPath.Substring(0, length + 1);
							text = text.Trim();
							if (text.Length > 1)
							{
								text = text.TrimEnd(new char[] { '/' });
							}
						}
						matchedPrefix = spprefix;
						text3 = text;
						break;
					case SPPrefixType.WildcardInclusion:
					{
						if ((serverRelativeRequestPath.Length <= num + 1 || serverRelativeRequestPath[num] != '/') && (!string.IsNullOrEmpty(spprefix.Name) || serverRelativeRequestPath.Length == 1))
						{
							goto IL_0159;
						}
						int num2 = serverRelativeRequestPath.IndexOf('/', num + 1);
						if (num2 < 0)
						{
							text = serverRelativeRequestPath;
						}
						else
						{
							text = serverRelativeRequestPath.Substring(0, num2);
						}
						matchedPrefix = spprefix;
						text3 = text;
						break;
					}
					case SPPrefixType.Exclusion:
						goto IL_0159;
					default:
						goto IL_0159;
					}
					return text3;
				}
				IL_0159:;
			}
			return null;
		}

		// Token: 0x060064AE RID: 25774 RVA: 0x002F72FC File Offset: 0x002F54FC
		internal string ToXmlString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.CurrentCulture));
			StringBuilder stringBuilder2 = new StringBuilder();
			XmlTextWriter xmlTextWriter2 = new XmlTextWriter(new StringWriter(stringBuilder2, CultureInfo.CurrentCulture));
			xmlTextWriter.WriteStartElement("inclusions");
			xmlTextWriter2.WriteStartElement("exclusions");
			foreach (SPPrefix spprefix in this.m_Prefixes)
			{
				switch (spprefix.PrefixType)
				{
				case SPPrefixType.ExplicitInclusion:
					xmlTextWriter.WriteElementString("inclusion", "/" + spprefix.Name);
					break;
				case SPPrefixType.WildcardInclusion:
				{
					string text;
					if (string.IsNullOrEmpty(spprefix.Name))
					{
						text = "/*";
					}
					else
					{
						text = "/" + spprefix.Name + "/*";
					}
					xmlTextWriter.WriteElementString("inclusion", text);
					break;
				}
				case SPPrefixType.Exclusion:
					xmlTextWriter2.WriteElementString("exclusion", "/" + spprefix.Name);
					break;
				}
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter2.WriteEndElement();
			xmlTextWriter.Close();
			xmlTextWriter2.Close();
			return "<filter>" + stringBuilder.ToString() + stringBuilder2.ToString() + "</filter>";
		}

		// Token: 0x060064AF RID: 25775 RVA: 0x002F7460 File Offset: 0x002F5660
		IEnumerator<SPPrefix> IEnumerable<SPPrefix>.GetEnumerator()
		{
			return base.GetTypedEnumerator<SPPrefix>();
		}

		// Token: 0x04003BF7 RID: 15351
		[Persisted]
		private List<SPPrefix> m_Prefixes;

		// Token: 0x04003BF8 RID: 15352
		[Persisted]
		private bool m_HostHeaderPrefixCollection;

		// Token: 0x04003BF9 RID: 15353
		private SPPrefix[] m_SortedPrefixes;

		// Token: 0x04003BFA RID: 15354
		private Dictionary<string, SPPrefixType> m_PrefixHash;

		// Token: 0x02000981 RID: 2433
		private class SPPrefixComparer : IComparer<string>
		{
			// Token: 0x060064B0 RID: 25776 RVA: 0x002F7468 File Offset: 0x002F5668
			public int Compare(string a, string b)
			{
				if (b.Length > a.Length)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x060064B1 RID: 25777 RVA: 0x002F747B File Offset: 0x002F567B
			public bool Equals(string a, string b)
			{
				return false;
			}

			// Token: 0x060064B2 RID: 25778 RVA: 0x002F747E File Offset: 0x002F567E
			public int GetHashCode(string s)
			{
				return s.Length;
			}
		}
	}
}
