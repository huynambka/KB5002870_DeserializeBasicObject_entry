using System;
using System.Collections;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FBE RID: 4030
	[XmlInclude(typeof(string))]
	[Obsolete("The HashtableWrapper class is no longer supported and will be removed in a future release.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class HashtableWrapper
	{
		// Token: 0x0600A3A4 RID: 41892 RVA: 0x004214AB File Offset: 0x0041F6AB
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public HashtableWrapper()
			: this(new Hashtable())
		{
		}

		// Token: 0x0600A3A5 RID: 41893 RVA: 0x004214B8 File Offset: 0x0041F6B8
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public HashtableWrapper(Hashtable table)
		{
			this._Hashtable = table;
		}

		// Token: 0x170031D7 RID: 12759
		// (get) Token: 0x0600A3A6 RID: 41894 RVA: 0x004214C7 File Offset: 0x0041F6C7
		[XmlIgnore]
		public Hashtable Table
		{
			get
			{
				return this._Hashtable;
			}
		}

		// Token: 0x170031D8 RID: 12760
		// (get) Token: 0x0600A3A7 RID: 41895 RVA: 0x004214D0 File Offset: 0x0041F6D0
		// (set) Token: 0x0600A3A8 RID: 41896 RVA: 0x00421558 File Offset: 0x0041F758
		public HashtableWrapper.Pair[] Pairs
		{
			get
			{
				HashtableWrapper.Pair[] array = new HashtableWrapper.Pair[this._Hashtable.Keys.Count];
				int num = 0;
				foreach (object obj in this._Hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					array[num++] = new HashtableWrapper.Pair(dictionaryEntry.Key, dictionaryEntry.Value);
				}
				return array;
			}
			set
			{
				int num = value.Length;
				this._Hashtable.Clear();
				for (int i = 0; i < num; i++)
				{
					this._Hashtable.Add(value[i].Name, value[i].Value);
				}
			}
		}

		// Token: 0x04005DF4 RID: 24052
		private Hashtable _Hashtable;

		// Token: 0x02000FBF RID: 4031
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public class Pair
		{
			// Token: 0x0600A3A9 RID: 41897 RVA: 0x0042159D File Offset: 0x0041F79D
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			public Pair(object name, object val)
			{
				this.Name = name;
				this.Value = val;
			}

			// Token: 0x0600A3AA RID: 41898 RVA: 0x004215B3 File Offset: 0x0041F7B3
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			public Pair()
			{
			}

			// Token: 0x04005DF5 RID: 24053
			public object Name;

			// Token: 0x04005DF6 RID: 24054
			public object Value;
		}
	}
}
