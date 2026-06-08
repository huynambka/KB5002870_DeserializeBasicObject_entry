using System;
using System.Collections.Generic;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200301E RID: 12318
	internal class SPUserCodeWebPartSerializer : BinaryWebPartSerializer
	{
		// Token: 0x0601DD1B RID: 122139 RVA: 0x00A4E021 File Offset: 0x00A4C221
		internal SPUserCodeWebPartSerializer(SPWebPartManager manager, WebPart webPart)
			: this(manager, webPart, true)
		{
		}

		// Token: 0x0601DD1C RID: 122140 RVA: 0x00A4E02C File Offset: 0x00A4C22C
		internal SPUserCodeWebPartSerializer(SPWebPartManager manager, WebPart webPart, bool enforcePropertiesValidated)
			: base(manager, webPart)
		{
			this.m_personalizableDictionaries = null;
			this.m_enforcePropertiesValidated = enforcePropertiesValidated;
		}

		// Token: 0x0601DD1D RID: 122141 RVA: 0x00A4E044 File Offset: 0x00A4C244
		protected override void OnBeginSerialize()
		{
			if (this.m_enforcePropertiesValidated)
			{
				SPUserCodeWebPart spuserCodeWebPart = base.WebPart as SPUserCodeWebPart;
				spuserCodeWebPart.EnsurePropertiesValidForDatabasePersistence(base.WebPartManager);
			}
		}

		// Token: 0x0601DD1E RID: 122142 RVA: 0x00A4E071 File Offset: 0x00A4C271
		protected internal override Dictionary<string, SPPersonalizablePropertyEntry>[] GetPersonalizableProperties()
		{
			this.EnsurePropertyDictionariesCreated();
			return this.m_personalizableDictionaries;
		}

		// Token: 0x0601DD1F RID: 122143 RVA: 0x00A4E07F File Offset: 0x00A4C27F
		protected override string[][] GetUnverifiedPersonalizableProperties()
		{
			this.EnsurePropertyDictionariesCreated();
			return this.m_unverifiedProperties;
		}

		// Token: 0x0601DD20 RID: 122144 RVA: 0x00A4E090 File Offset: 0x00A4C290
		private void EnsurePropertyDictionariesCreated()
		{
			if (this.m_personalizableDictionaries == null)
			{
				Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(WebPart));
				Dictionary<string, SPPersonalizablePropertyEntry> dictionary = null;
				SPUserCodeWebPart spuserCodeWebPart = base.WebPart as SPUserCodeWebPart;
				if (spuserCodeWebPart != null)
				{
					Dictionary<string, string> dictionary2 = null;
					dictionary = SPWebPartReflectionHelper.CreatePersonalizablePropertyDictionary();
					foreach (object obj in spuserCodeWebPart.Properties)
					{
						SPUserCodeProperty spuserCodeProperty = (SPUserCodeProperty)obj;
						if (spuserCodeProperty.PersonalizableAttribute != null)
						{
							this.AddItemToExtendedPersionalizablePropertiesDictionary(personalizableProperties, dictionary, spuserCodeProperty, spuserCodeProperty.PersonalizableAttribute.Scope);
						}
						else
						{
							if (dictionary2 == null)
							{
								dictionary2 = new Dictionary<string, string>();
							}
							dictionary2.Add(spuserCodeProperty.Name, spuserCodeProperty.Value);
						}
					}
					if (dictionary2 != null && dictionary2.Count > 0)
					{
						this.m_unverifiedProperties = new string[dictionary2.Count][];
						int num = 0;
						foreach (string text in dictionary2.Keys)
						{
							this.m_unverifiedProperties[num] = new string[2];
							this.m_unverifiedProperties[num][0] = text;
							this.m_unverifiedProperties[num][1] = dictionary2[text];
							num++;
						}
					}
				}
				this.m_personalizableDictionaries = new Dictionary<string, SPPersonalizablePropertyEntry>[] { personalizableProperties, dictionary };
			}
		}

		// Token: 0x0601DD21 RID: 122145 RVA: 0x00A4E210 File Offset: 0x00A4C410
		protected override Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
		{
			return SPWebPartReflectionHelper.GetNonPersonalizableProperties(typeof(WebPart));
		}

		// Token: 0x0601DD22 RID: 122146 RVA: 0x00A4E221 File Offset: 0x00A4C421
		protected override object ConvertPropertyValueToLinkFixup(object property, object value)
		{
			if (property is SPUserCodePropertyEntry && value is Pair)
			{
				value = SPUserCodePropertyPersistence.GetPopertyValueFromPersisted((Pair)value);
			}
			return value;
		}

		// Token: 0x0601DD23 RID: 122147 RVA: 0x00A4E241 File Offset: 0x00A4C441
		protected override object ConvertFromLinkFixupToPropertyValue(object property, object value)
		{
			if (property is SPUserCodePropertyEntry)
			{
				value = ((SPUserCodePropertyEntry)property).ConvertToPersisted(value);
			}
			return value;
		}

		// Token: 0x0601DD24 RID: 122148 RVA: 0x00A4E25A File Offset: 0x00A4C45A
		protected override bool DoesPersonalizedPropertValueMatchDefaultValue(SPPersonalizablePropertyEntry spPersonalizablePropertyEntry, object value, Control defaultControl)
		{
			return spPersonalizablePropertyEntry.IsWebPartBaseProperty && base.DoesPersonalizedPropertValueMatchDefaultValue(spPersonalizablePropertyEntry, value, defaultControl);
		}

		// Token: 0x0601DD25 RID: 122149 RVA: 0x00A4E270 File Offset: 0x00A4C470
		private void AddItemToExtendedPersionalizablePropertiesDictionary(Dictionary<string, SPPersonalizablePropertyEntry> baseProperties, Dictionary<string, SPPersonalizablePropertyEntry> dictionary, SPUserCodeProperty userCodeProperty, PersonalizationScope scope)
		{
			if (!baseProperties.ContainsKey(userCodeProperty.Name))
			{
				SPUserCodePropertyEntry spuserCodePropertyEntry = new SPUserCodePropertyEntry(userCodeProperty, scope);
				dictionary[userCodeProperty.Name] = spuserCodePropertyEntry;
			}
		}

		// Token: 0x04018F9D RID: 102301
		private Dictionary<string, SPPersonalizablePropertyEntry>[] m_personalizableDictionaries;

		// Token: 0x04018F9E RID: 102302
		private string[][] m_unverifiedProperties;

		// Token: 0x04018F9F RID: 102303
		private bool m_enforcePropertiesValidated;
	}
}
