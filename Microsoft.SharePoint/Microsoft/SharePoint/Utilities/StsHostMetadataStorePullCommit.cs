using System;
using System.Collections;
using System.Collections.Generic;
using Cobalt;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001148 RID: 4424
	internal class StsHostMetadataStorePullCommit : HostMetadataStore
	{
		// Token: 0x0600B16F RID: 45423 RVA: 0x00479737 File Offset: 0x00477937
		public StsHostMetadataStorePullCommit(SPFile spFile, SPFileSaveBinaryParameters saveBinaryParams)
		{
			this.m_spFile = spFile;
			this.SaveBinaryParamsWithProperties = saveBinaryParams;
		}

		// Token: 0x17003545 RID: 13637
		// (get) Token: 0x0600B170 RID: 45424 RVA: 0x0047974D File Offset: 0x0047794D
		// (set) Token: 0x0600B171 RID: 45425 RVA: 0x00479755 File Offset: 0x00477955
		public SPFileSaveBinaryParameters SaveBinaryParamsWithProperties { get; set; }

		// Token: 0x0600B172 RID: 45426 RVA: 0x00479760 File Offset: 0x00477960
		public override void ExecuteQuery(IEnumerable<HostMetadataStore.Query> queries)
		{
			foreach (HostMetadataStore.Query query in queries)
			{
				if (query is HostMetadataStore.KeyQuery)
				{
					HostMetadataStore.KeyQuery keyQuery = query as HostMetadataStore.KeyQuery;
					object property = this.m_spFile.GetProperty(StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + keyQuery.Key);
					keyQuery.Value = ((property != null) ? new Property(keyQuery.Key, PropertyValue.FromObject(property, false)) : null);
					break;
				}
				if (query is HostMetadataStore.FullQuery)
				{
					HostMetadataStore.FullQuery fullQuery = query as HostMetadataStore.FullQuery;
					List<KeyValuePair<string, Property>> list = new List<KeyValuePair<string, Property>>();
					foreach (object obj in this.m_spFile.Properties.Keys)
					{
						string text = (string)obj;
						if (text.StartsWith(StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix))
						{
							PropertyValue propertyValue = PropertyValue.FromObject(this.m_spFile.GetProperty(text), true);
							if (propertyValue != null)
							{
								string text2 = text.Substring(StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix.Length);
								list.Add(new KeyValuePair<string, Property>(text2, new Property(text2, propertyValue)));
							}
						}
					}
					fullQuery.Results = list;
				}
			}
		}

		// Token: 0x0600B173 RID: 45427 RVA: 0x004798D8 File Offset: 0x00477AD8
		public override HostMetadataStore.Update CreateUpdate()
		{
			if (this.SaveBinaryParamsWithProperties == null)
			{
				throw new InvalidOperationException("Can't update StsHostMetadataStorePullCommit without a valid hashtable");
			}
			return new StsHostMetadataStorePullCommit.UpdateImpl(this);
		}

		// Token: 0x17003546 RID: 13638
		// (get) Token: 0x0600B174 RID: 45428 RVA: 0x004798F4 File Offset: 0x00477AF4
		public override string UniqueIdForCurrentUser
		{
			get
			{
				if (this.m_spFile == null || this.m_spFile.Web == null || this.m_spFile.Web.CurrentUser == null)
				{
					return "Unknown User";
				}
				return this.m_spFile.Web.CurrentUser.LoginName;
			}
		}

		// Token: 0x04006592 RID: 26002
		private SPFile m_spFile;

		// Token: 0x04006593 RID: 26003
		public static string CobaltMetadataKeyPrefix = "vti_cobalt_";

		// Token: 0x02001149 RID: 4425
		private class UpdateImpl : HostMetadataStore.Update
		{
			// Token: 0x0600B176 RID: 45430 RVA: 0x0047994F File Offset: 0x00477B4F
			public UpdateImpl(StsHostMetadataStorePullCommit parent)
			{
				this.m_parent = parent;
			}

			// Token: 0x0600B177 RID: 45431 RVA: 0x00479960 File Offset: 0x00477B60
			public override void Set(string key, PropertyValue value)
			{
				try
				{
					Hashtable hashtable = SPUtility.HashtableFromArray(this.m_parent.SaveBinaryParamsWithProperties.Properties);
					hashtable[StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + key] = value.SerializeToXmlText();
					this.m_parent.SaveBinaryParamsWithProperties.Properties = SPUtility.ArrayFromHashtable(hashtable);
				}
				catch (InvalidOperationException)
				{
					ULS.SendTraceTag(17364429U, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.Unexpected, "Failed to write property to property bag (atom was too large)");
				}
			}

			// Token: 0x0600B178 RID: 45432 RVA: 0x004799DC File Offset: 0x00477BDC
			public override void Remove(string key)
			{
				Hashtable hashtable = SPUtility.HashtableFromArray(this.m_parent.SaveBinaryParamsWithProperties.Properties);
				hashtable[StsHostMetadataStorePullCommit.CobaltMetadataKeyPrefix + key] = null;
				this.m_parent.SaveBinaryParamsWithProperties.Properties = SPUtility.ArrayFromHashtable(hashtable);
			}

			// Token: 0x0600B179 RID: 45433 RVA: 0x00479A27 File Offset: 0x00477C27
			public override void Abort()
			{
			}

			// Token: 0x0600B17A RID: 45434 RVA: 0x00479A29 File Offset: 0x00477C29
			protected override void OnCommit()
			{
			}

			// Token: 0x04006595 RID: 26005
			private readonly StsHostMetadataStorePullCommit m_parent;
		}
	}
}
