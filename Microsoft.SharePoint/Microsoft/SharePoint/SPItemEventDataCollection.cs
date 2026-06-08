using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001367 RID: 4967
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPItemEventDataCollection : IEnumerable
	{
		// Token: 0x0600C641 RID: 50753 RVA: 0x004FD58F File Offset: 0x004FB78F
		internal SPItemEventDataCollection(object properties, bool marshalOnDemand, bool allowChanges)
		{
			this.m_marshalOnDemand = marshalOnDemand;
			this.m_propertiesParam = properties;
			this.m_allowChanges = allowChanges;
			if (!marshalOnDemand)
			{
				this.SetProperties();
			}
		}

		// Token: 0x17003BD8 RID: 15320
		public object this[string key]
		{
			get
			{
				return this.Properties[key];
			}
			set
			{
				if (this.m_allowChanges || key == "vti_ignorecomplianceflagforfile")
				{
					this.Properties[key] = value;
					this.ChangedProperties[key] = value;
					return;
				}
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "EventPropertiesCannotBeChanged", new object[0]);
				throw new InvalidOperationException(@string);
			}
		}

		// Token: 0x0600C644 RID: 50756 RVA: 0x004FD61D File Offset: 0x004FB81D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator GetEnumerator()
		{
			return this.Properties.GetEnumerator();
		}

		// Token: 0x0600C645 RID: 50757 RVA: 0x004FD62A File Offset: 0x004FB82A
		internal object[,] GetChangedProperties()
		{
			return SPUtility.ArrayFromHashtable(this.m_changedProperties);
		}

		// Token: 0x17003BD9 RID: 15321
		// (get) Token: 0x0600C646 RID: 50758 RVA: 0x004FD637 File Offset: 0x004FB837
		internal Hashtable Properties
		{
			get
			{
				if (this.m_properties == null && this.m_marshalOnDemand)
				{
					this.SetProperties();
				}
				return this.m_properties;
			}
		}

		// Token: 0x0600C647 RID: 50759 RVA: 0x004FD655 File Offset: 0x004FB855
		private void SetProperties()
		{
			this.m_properties = SPUtility.HashtableFromArray(this.m_propertiesParam);
		}

		// Token: 0x17003BDA RID: 15322
		// (get) Token: 0x0600C648 RID: 50760 RVA: 0x004FD668 File Offset: 0x004FB868
		public Hashtable ChangedProperties
		{
			get
			{
				if (this.m_changedProperties == null)
				{
					this.m_changedProperties = new Hashtable();
				}
				return this.m_changedProperties;
			}
		}

		// Token: 0x17003BDB RID: 15323
		// (get) Token: 0x0600C649 RID: 50761 RVA: 0x004FD683 File Offset: 0x004FB883
		[SubsetCallableIncludeInternalMember]
		internal bool PropertiesChanged
		{
			get
			{
				return this.m_changedProperties != null && this.m_changedProperties.Count > 0;
			}
		}

		// Token: 0x04008055 RID: 32853
		[NonSerialized]
		private object m_propertiesParam;

		// Token: 0x04008056 RID: 32854
		private bool m_marshalOnDemand;

		// Token: 0x04008057 RID: 32855
		private bool m_allowChanges;

		// Token: 0x04008058 RID: 32856
		private Hashtable m_properties;

		// Token: 0x04008059 RID: 32857
		private Hashtable m_changedProperties;
	}
}
