using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200300E RID: 12302
	internal class BinaryWebPartSerializerWriter : IBinaryWebPartDatabaseSerializedData
	{
		// Token: 0x0601DC8C RID: 121996 RVA: 0x00A4A76C File Offset: 0x00A4896C
		internal BinaryWebPartSerializerWriter(SPSerializationBinderBase binder, SerializationMode serializationMode)
		{
			if (binder == null)
			{
				throw new ArgumentNullException("binder");
			}
			this.m_serializationBinder = binder;
			this.m_serializationMode = serializationMode;
			this.m_propertyDictionary = new List<BinaryWebPartSerializerWriter.PropertyData>[8];
		}

		// Token: 0x0601DC8D RID: 121997 RVA: 0x00A4A79C File Offset: 0x00A4899C
		internal void AddPersonalizedProperty(string propName, object propValue, PersonalizationScope scope, ArrayList links)
		{
			BinaryWebPartSerializerWriter.PropertyData propertyData = new BinaryWebPartSerializerWriter.PropertyData(propName, propValue, links);
			int num = ((PersonalizationScope.Shared == scope) ? 0 : 1);
			this.AddPropertyData(num, propertyData);
		}

		// Token: 0x0601DC8E RID: 121998 RVA: 0x00A4A7C4 File Offset: 0x00A489C4
		internal void AddNonPersonalizedProperty(string propName, object propValue, PersonalizationScope scope, ArrayList links)
		{
			BinaryWebPartSerializerWriter.PropertyData propertyData = new BinaryWebPartSerializerWriter.PropertyData(propName, propValue, links);
			int num = ((PersonalizationScope.Shared == scope) ? 2 : 3);
			this.AddPropertyData(num, propertyData);
		}

		// Token: 0x0601DC8F RID: 121999 RVA: 0x00A4A7EC File Offset: 0x00A489EC
		internal void AddIPersonalizableProperty(string propName, object propValue, PersonalizationScope scope)
		{
			BinaryWebPartSerializerWriter.PropertyData propertyData = new BinaryWebPartSerializerWriter.PropertyData(propName, propValue, null);
			int num = ((PersonalizationScope.Shared == scope) ? 4 : 5);
			this.AddPropertyData(num, propertyData);
		}

		// Token: 0x0601DC90 RID: 122000 RVA: 0x00A4A814 File Offset: 0x00A48A14
		internal void AddAttachedProperty(string propName, object propValue, PersonalizationScope scope, ArrayList links)
		{
			BinaryWebPartSerializerWriter.PropertyData propertyData = new BinaryWebPartSerializerWriter.PropertyData(propName, propValue, links);
			int num = ((PersonalizationScope.Shared == scope) ? 6 : 7);
			this.AddPropertyData(num, propertyData);
		}

		// Token: 0x0601DC91 RID: 122001 RVA: 0x00A4A83C File Offset: 0x00A48A3C
		private void AddPropertyData(int dictionaryKey, BinaryWebPartSerializerWriter.PropertyData propData)
		{
			if (this.m_propertyDictionary[dictionaryKey] == null)
			{
				this.m_propertyDictionary[dictionaryKey] = new List<BinaryWebPartSerializerWriter.PropertyData>();
			}
			this.m_propertyDictionary[dictionaryKey].Add(propData);
		}

		// Token: 0x0601DC92 RID: 122002 RVA: 0x00A4A863 File Offset: 0x00A48A63
		byte[] IBinaryWebPartDatabaseSerializedData.GetUserData()
		{
			this.EnsureSerializedUserDataIsCreated();
			return this.m_userData;
		}

		// Token: 0x0601DC93 RID: 122003 RVA: 0x00A4A871 File Offset: 0x00A48A71
		byte[] IBinaryWebPartDatabaseSerializedData.GetSharedData()
		{
			if (SerializationMode.UserAndShared != this.m_serializationMode)
			{
				throw new InvalidOperationException();
			}
			this.EnsureSerializedSharedDataIsCreated();
			return this.m_sharedData;
		}

		// Token: 0x0601DC94 RID: 122004 RVA: 0x00A4A88E File Offset: 0x00A48A8E
		string[] IBinaryWebPartDatabaseSerializedData.GetSharedDataLinks()
		{
			if (SerializationMode.UserAndShared != this.m_serializationMode)
			{
				throw new InvalidOperationException();
			}
			this.EnsureSerializedSharedDataIsCreated();
			return this.m_links;
		}

		// Token: 0x0601DC95 RID: 122005 RVA: 0x00A4A8AC File Offset: 0x00A48AAC
		private void EnsureSerializedUserDataIsCreated()
		{
			if (!this.m_userSerializedDataCreated)
			{
				string[] array;
				this.m_userData = this.Serialize(PersonalizationScope.User, out array);
				this.m_userSerializedDataCreated = true;
			}
		}

		// Token: 0x17009924 RID: 39204
		// (get) Token: 0x0601DC96 RID: 122006 RVA: 0x00A4A8D7 File Offset: 0x00A48AD7
		internal SPSerializationBinderBase SerializationBinder
		{
			get
			{
				return this.m_serializationBinder;
			}
		}

		// Token: 0x0601DC97 RID: 122007 RVA: 0x00A4A8DF File Offset: 0x00A48ADF
		private void EnsureSerializedSharedDataIsCreated()
		{
			if (!this.m_sharedSerializedDataCreated)
			{
				this.m_sharedData = this.Serialize(PersonalizationScope.Shared, out this.m_links);
				this.m_sharedSerializedDataCreated = true;
			}
		}

		// Token: 0x0601DC98 RID: 122008 RVA: 0x00A4A904 File Offset: 0x00A48B04
		private byte[] Serialize(PersonalizationScope scope, out string[] links)
		{
			links = null;
			ArrayList arrayList = new ArrayList(100);
			arrayList.Add(2);
			arrayList.Add(3);
			arrayList.Add(0);
			int num = 0;
			ArrayList arrayList2 = new ArrayList(15);
			ArrayList arrayList3 = new ArrayList(15);
			if (PersonalizationScope.Shared == scope)
			{
				arrayList2.Add(4);
				arrayList2.Add(0);
			}
			int num2 = ((PersonalizationScope.Shared == scope) ? 2 : 3);
			List<BinaryWebPartSerializerWriter.PropertyData> list = this.m_propertyDictionary[num2];
			num += this.WriteSegment(BinaryWebPartSerializer.SegmentType.NonPersonalizableProperties, list, arrayList, arrayList2, arrayList3, true);
			num2 = ((PersonalizationScope.Shared == scope) ? 0 : 1);
			list = this.m_propertyDictionary[num2];
			num += this.WriteSegment(BinaryWebPartSerializer.SegmentType.PersonalizableProperties, list, arrayList, arrayList2, arrayList3, true);
			num2 = ((PersonalizationScope.Shared == scope) ? 6 : 7);
			list = this.m_propertyDictionary[num2];
			num += this.WriteSegment(BinaryWebPartSerializer.SegmentType.AttachedProperties, list, arrayList, arrayList2, arrayList3, true);
			num2 = ((PersonalizationScope.Shared == scope) ? 4 : 5);
			list = this.m_propertyDictionary[num2];
			num += this.WriteSegment(BinaryWebPartSerializer.SegmentType.IPersonalizableProperties, list, arrayList, arrayList2, arrayList3, false);
			if (arrayList3 != null && arrayList3.Count > 0 && PersonalizationScope.Shared == scope)
			{
				num++;
				int num3 = arrayList2.Count - 2;
				arrayList2[1] = num3;
				int count = arrayList2.Count;
				for (int i = 0; i < num3; i++)
				{
					arrayList2[2 + i] = (int)arrayList2[2 + i] + count;
				}
				arrayList.InsertRange(3, arrayList2);
			}
			if (num <= 0)
			{
				return null;
			}
			arrayList[2] = num;
			byte[] array = Utility.SerializeArrayList(this.m_serializationBinder, arrayList);
			if (arrayList3 != null && arrayList3.Count > 0)
			{
				links = (string[])arrayList3.ToArray(typeof(string));
			}
			return array;
		}

		// Token: 0x0601DC99 RID: 122009 RVA: 0x00A4AAC8 File Offset: 0x00A48CC8
		private int WriteSegment(BinaryWebPartSerializer.SegmentType segmentType, List<BinaryWebPartSerializerWriter.PropertyData> properties, ArrayList propertiesToSerialize, ArrayList linkMap, ArrayList links, bool tokenizeNames)
		{
			int num = 0;
			if (properties != null && properties.Count > 0)
			{
				propertiesToSerialize.Add((short)segmentType);
				int num2 = propertiesToSerialize.Add(0);
				num++;
				int num3 = 0;
				foreach (BinaryWebPartSerializerWriter.PropertyData propertyData in properties)
				{
					object obj = (tokenizeNames ? BinaryWebPartSerialization.TokenizeString(propertyData.Name) : propertyData.Name);
					propertiesToSerialize.Add(obj);
					int num4 = propertiesToSerialize.Add(propertyData.Value);
					num3 += 2;
					if (propertyData.Links != null && propertyData.Links.Length > 0)
					{
						foreach (string text in propertyData.Links)
						{
							links.Add(text);
						}
						linkMap.Add(num4);
					}
				}
				propertiesToSerialize[num2] = num3;
			}
			return num;
		}

		// Token: 0x04018F2E RID: 102190
		private const int PersonalizedSharedDictionaryKey = 0;

		// Token: 0x04018F2F RID: 102191
		private const int PersonalizedUserDictionaryKey = 1;

		// Token: 0x04018F30 RID: 102192
		private const int NonPersonalizedSharedDictionaryKey = 2;

		// Token: 0x04018F31 RID: 102193
		private const int NonPersonalizedUserDictionaryKey = 3;

		// Token: 0x04018F32 RID: 102194
		private const int IPersonalizableSharedDictionaryKey = 4;

		// Token: 0x04018F33 RID: 102195
		private const int IPersonalizableUserDictionaryKey = 5;

		// Token: 0x04018F34 RID: 102196
		private const int AttachedPropertySharedDictionaryKey = 6;

		// Token: 0x04018F35 RID: 102197
		private const int AttachedPropertyUserDictionaryKey = 7;

		// Token: 0x04018F36 RID: 102198
		private const int MaxDictionaryKey = 7;

		// Token: 0x04018F37 RID: 102199
		private SerializationMode m_serializationMode;

		// Token: 0x04018F38 RID: 102200
		private List<BinaryWebPartSerializerWriter.PropertyData>[] m_propertyDictionary;

		// Token: 0x04018F39 RID: 102201
		private SPSerializationBinderBase m_serializationBinder;

		// Token: 0x04018F3A RID: 102202
		private bool m_sharedSerializedDataCreated;

		// Token: 0x04018F3B RID: 102203
		private bool m_userSerializedDataCreated;

		// Token: 0x04018F3C RID: 102204
		private byte[] m_sharedData;

		// Token: 0x04018F3D RID: 102205
		private byte[] m_userData;

		// Token: 0x04018F3E RID: 102206
		private string[] m_links;

		// Token: 0x0200300F RID: 12303
		private class PropertyData
		{
			// Token: 0x0601DC9A RID: 122010 RVA: 0x00A4ABDC File Offset: 0x00A48DDC
			internal PropertyData(string name, object value, ArrayList links)
			{
				this.Name = name;
				this.Value = value;
				if (links != null && links.Count > 0)
				{
					this.Links = (string[])links.ToArray(typeof(string));
				}
			}

			// Token: 0x17009925 RID: 39205
			// (get) Token: 0x0601DC9B RID: 122011 RVA: 0x00A4AC19 File Offset: 0x00A48E19
			// (set) Token: 0x0601DC9C RID: 122012 RVA: 0x00A4AC21 File Offset: 0x00A48E21
			internal string Name { get; set; }

			// Token: 0x17009926 RID: 39206
			// (get) Token: 0x0601DC9D RID: 122013 RVA: 0x00A4AC2A File Offset: 0x00A48E2A
			// (set) Token: 0x0601DC9E RID: 122014 RVA: 0x00A4AC32 File Offset: 0x00A48E32
			internal object Value { get; set; }

			// Token: 0x17009927 RID: 39207
			// (get) Token: 0x0601DC9F RID: 122015 RVA: 0x00A4AC3B File Offset: 0x00A48E3B
			// (set) Token: 0x0601DCA0 RID: 122016 RVA: 0x00A4AC43 File Offset: 0x00A48E43
			internal string[] Links { get; set; }
		}
	}
}
