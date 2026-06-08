using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02003567 RID: 13671
	[Designer(typeof(SPControlDesigner))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ItemPicker : EntityEditorWithPicker, IDesignerEventAccessor
	{
		// Token: 0x0601FCE8 RID: 130280 RVA: 0x00B058F8 File Offset: 0x00B03AF8
		public ItemPicker()
		{
			char[] array = new char[1];
			base.EntitySeparators = array;
			base.PickerDialogType = typeof(ItemPickerDialog);
			string text = "/" + SPUtility.ContextLayoutsFolder + "/images/";
			base.CheckButtonImageName = text + "EntityInstanceResolver.png";
			this.BrowseButtonImageName = text + "EntityInstancePicker.png";
			this.DisabledCheckNamesButtonImageName = text + "DisEntityInstanceResolver.png";
			this.DisabledBrowseButtonImageName = text + "DisEntityInstancePicker.png";
			this.DialogImage = text + "bizpicker.gif";
			this.DialogTitle = SPResource.GetString("BusinessDataItemPicker_DialogTitle_StaticText", new object[0]);
			base.Title = SPResource.GetString("BusinessDataItemPicker_PickerTextBoxToolTip", new object[0]);
			base.ShowEntityDisplayTextInTextBox = true;
			base.DoEncodeErrorMessage = false;
		}

		// Token: 0x1700A35A RID: 41818
		// (get) Token: 0x0601FCE9 RID: 130281 RVA: 0x00B059CD File Offset: 0x00B03BCD
		public override string CheckItemToolTip
		{
			get
			{
				return SPResource.GetString("BusinessDataItemPicker_ResolveButtonToolTip", new object[0]);
			}
		}

		// Token: 0x1700A35B RID: 41819
		// (get) Token: 0x0601FCEA RID: 130282 RVA: 0x00B059DF File Offset: 0x00B03BDF
		public override string BrowseButtonToolTip
		{
			get
			{
				return SPResource.GetString("BusinessDataItemPicker_BrowseButtonToolTip", new object[0]);
			}
		}

		// Token: 0x1700A35C RID: 41820
		// (get) Token: 0x0601FCEB RID: 130283 RVA: 0x00B059F4 File Offset: 0x00B03BF4
		// (set) Token: 0x0601FCEC RID: 130284 RVA: 0x00B05A17 File Offset: 0x00B03C17
		public override string CssClass
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				string cssClass = base.CssClass;
				if (string.IsNullOrEmpty(cssClass))
				{
					return "ms-usereditor";
				}
				return cssClass;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.CssClass = value;
			}
		}

		// Token: 0x1700A35D RID: 41821
		// (get) Token: 0x0601FCED RID: 130285 RVA: 0x00B05A20 File Offset: 0x00B03C20
		// (set) Token: 0x0601FCEE RID: 130286 RVA: 0x00B05A28 File Offset: 0x00B03C28
		public bool PreserveComplexTypes
		{
			get
			{
				return this.preserveComplexTypes;
			}
			set
			{
				this.preserveComplexTypes = value;
			}
		}

		// Token: 0x1700A35E RID: 41822
		// (get) Token: 0x0601FCEF RID: 130287 RVA: 0x00B05A31 File Offset: 0x00B03C31
		public string SystemInstanceName
		{
			get
			{
				return this.ExtendedData.SystemInstanceName;
			}
		}

		// Token: 0x1700A35F RID: 41823
		// (get) Token: 0x0601FCF0 RID: 130288 RVA: 0x00B05A3E File Offset: 0x00B03C3E
		public string EntityName
		{
			get
			{
				return this.ExtendedData.EntityName;
			}
		}

		// Token: 0x1700A360 RID: 41824
		// (get) Token: 0x0601FCF1 RID: 130289 RVA: 0x00B05A4B File Offset: 0x00B03C4B
		public string EntityNamespace
		{
			get
			{
				return this.ExtendedData.EntityNamespace;
			}
		}

		// Token: 0x1700A361 RID: 41825
		// (get) Token: 0x0601FCF2 RID: 130290 RVA: 0x00B05A58 File Offset: 0x00B03C58
		public bool UsesFileBackedMetadataCatalog
		{
			get
			{
				return this.ExtendedData.UsesFileBackedMetadataCatalog;
			}
		}

		// Token: 0x1700A362 RID: 41826
		// (get) Token: 0x0601FCF3 RID: 130291 RVA: 0x00B05A65 File Offset: 0x00B03C65
		internal IMetadataCatalog MetadataCatalog
		{
			get
			{
				if (this.metadataCatalog == null)
				{
					this.metadataCatalog = (this.UsesFileBackedMetadataCatalog ? BdcClientUtil.GetFileBackedMetadataCatalog(SPContext.Current.Web, null) : BdcClientUtil.MetadataCatalog);
				}
				return this.metadataCatalog;
			}
		}

		// Token: 0x1700A363 RID: 41827
		// (get) Token: 0x0601FCF4 RID: 130292 RVA: 0x00B05A9A File Offset: 0x00B03C9A
		private ILobSystemInstance SystemInstance
		{
			get
			{
				if (this.lobSystemInstance == null)
				{
					this.lobSystemInstance = this.BdcEntity.GetLobSystem().GetLobSystemInstances()[this.SystemInstanceName];
				}
				return this.lobSystemInstance;
			}
		}

		// Token: 0x1700A364 RID: 41828
		// (get) Token: 0x0601FCF5 RID: 130293 RVA: 0x00B05ACB File Offset: 0x00B03CCB
		private IEntity BdcEntity
		{
			get
			{
				if (this.bdcEntity == null)
				{
					this.bdcEntity = BdcClientUtil.GetEntity(this.MetadataCatalog, this.EntityNamespace, this.EntityName);
				}
				return this.bdcEntity;
			}
		}

		// Token: 0x0601FCF6 RID: 130294 RVA: 0x00B05AF8 File Offset: 0x00B03CF8
		private ITypeDescriptor GetDefaultSpecificFinderViewTypeDescriptor(IEntity entity, string columnName)
		{
			ITypeDescriptor typeDescriptor = null;
			foreach (IField field in entity.GetDefaultSpecificFinderView().Fields)
			{
				if (field.Name == columnName)
				{
					typeDescriptor = field.TypeDescriptor;
					break;
				}
			}
			return typeDescriptor;
		}

		// Token: 0x1700A365 RID: 41829
		// (get) Token: 0x0601FCF7 RID: 130295 RVA: 0x00B05B60 File Offset: 0x00B03D60
		public string PrimaryColumnName
		{
			get
			{
				return this.ExtendedData.PrimaryColumnName;
			}
		}

		// Token: 0x0601FCF8 RID: 130296 RVA: 0x00B05B6D File Offset: 0x00B03D6D
		public string[] GetSecondaryColumnNames()
		{
			return this.ExtendedData.GetSecondaryColumnNames();
		}

		// Token: 0x1700A366 RID: 41830
		// (get) Token: 0x0601FCF9 RID: 130297 RVA: 0x00B05B7C File Offset: 0x00B03D7C
		// (set) Token: 0x0601FCFA RID: 130298 RVA: 0x00B05C34 File Offset: 0x00B03E34
		public ItemPickerExtendedData ExtendedData
		{
			get
			{
				if (this.extendedData == null)
				{
					if (base.CustomProperty == null)
					{
						throw new InvalidOperationException();
					}
					byte[] array = Convert.FromBase64String(base.CustomProperty);
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					using (MemoryStream memoryStream = new MemoryStream(array))
					{
						Type[] array2 = new Type[] { typeof(ItemPickerExtendedData) };
						if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(memoryStream, array2, false, null, "ExtendedData"))
						{
							throw new InvalidOperationException();
						}
						binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(array2), false, null);
						this.extendedData = (ItemPickerExtendedData)binaryFormatter.Deserialize(memoryStream);
					}
				}
				return this.extendedData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				MemoryStream memoryStream = new MemoryStream();
				binaryFormatter.Serialize(memoryStream, value);
				memoryStream.Close();
				base.CustomProperty = Convert.ToBase64String(memoryStream.GetBuffer());
			}
		}

		// Token: 0x1700A367 RID: 41831
		// (get) Token: 0x0601FCFB RID: 130299 RVA: 0x00B05C7A File Offset: 0x00B03E7A
		public override string NoMatchesText
		{
			get
			{
				return SPResource.GetString("BusinessDataItemPicker_NoMatches_Text", new object[0]);
			}
		}

		// Token: 0x1700A368 RID: 41832
		// (get) Token: 0x0601FCFC RID: 130300 RVA: 0x00B05C8C File Offset: 0x00B03E8C
		public override string MoreItemsText
		{
			get
			{
				return SPResource.GetString("BusinessDataItemPicker_MoreItems_Text", new object[0]);
			}
		}

		// Token: 0x0601FCFD RID: 130301 RVA: 0x00B05CA0 File Offset: 0x00B03EA0
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.Enabled)
			{
				return;
			}
			try
			{
				string @string = SPResource.GetString("BusinessDataItemPicker_DialogTitle_Text", new object[0]);
				string text;
				if (this.BdcEntity.ContainsLocalizedDisplayName())
				{
					text = this.BdcEntity.GetLocalizedDisplayName();
				}
				else
				{
					text = this.BdcEntity.GetDefaultDisplayName();
				}
				this.DialogTitle = string.Format(CultureInfo.InvariantCulture, @string, new object[] { text });
			}
			catch (MetadataException ex)
			{
				ULS.SendTraceTag(892498540U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex.ToString());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(892498541U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failure loading item picker. {0}", new object[] { ex2 });
			}
		}

		// Token: 0x0601FCFE RID: 130302 RVA: 0x00B05D7C File Offset: 0x00B03F7C
		protected override void OnPreRender(EventArgs e)
		{
			bool flag = false;
			try
			{
				flag = this.BdcEntity.GetMethodInstances(MethodInstanceType.Finder).Count > 0;
			}
			catch (MetadataException ex)
			{
				ULS.SendTraceTag(1668903477U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Failure rendering item picker. {0}", new object[] { ex.ToString() });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1668903478U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Failure rendering item picker. {0}", new object[] { ex2.ToString() });
			}
			base.EnableBrowse = flag;
			base.OnPreRender(e);
			if (base.IsBrowseButtonEnabled)
			{
				base.Attributes["onmodaldialogclose"] = string.Format("{{ var browseElement = document.getElementById('{0}'); browseElement && browseElement.focus(); }}", base.BrowseButtonAbsoluteId);
			}
		}

		// Token: 0x0601FCFF RID: 130303 RVA: 0x00B05E4C File Offset: 0x00B0404C
		public override void Validate()
		{
			base.Validate();
			if (!base.IsValid)
			{
				if (base.Entities.Count == 0 && !base.AllowEmpty)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_MissingRequiredField", new object[0]);
					return;
				}
				if (!string.IsNullOrEmpty(this.itemPickerErrorMessage))
				{
					base.ErrorMessage = this.itemPickerErrorMessage;
					return;
				}
				if (this.PreferContentEditableDiv)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoExactMatch_IE", new object[0]);
					return;
				}
				if (base.UseContentEditableControl)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoExactMatch_IE", new object[0]);
					return;
				}
				base.ErrorMessage = SPResource.GetString("BusinessDataItemPicker_NoExactMatch", new object[0]);
			}
		}

		// Token: 0x0601FD00 RID: 130304 RVA: 0x00B05F04 File Offset: 0x00B04104
		public override PickerEntity ValidateEntity(PickerEntity pe)
		{
			bool flag = false;
			bool flag2 = false;
			AuthenticationException ex = null;
			if (pe == null)
			{
				throw new ArgumentNullException("pe");
			}
			IEntityInstance entityInstance = null;
			this.CurrentMatches = new List<IEntityInstance>();
			if (!string.IsNullOrEmpty(pe.Key))
			{
				try
				{
					if (Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.IsEncodedIdentifier(pe.Key))
					{
						object[] array = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId(pe.Key);
						entityInstance = this.BdcEntity.FindSpecific(new Identity(array), this.SystemInstance);
						flag = true;
						this.CurrentMatches.Add(entityInstance);
					}
				}
				catch (AuthenticationException ex2)
				{
					ULS.SendTraceTag(1701476400U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex2.ToString());
					flag2 = true;
					ex = ex2;
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(892498542U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, ex3.ToString());
				}
			}
			if (entityInstance == null && !flag2)
			{
				try
				{
					IIdentifierCollection identifiers = this.BdcEntity.GetIdentifiers();
					Type identifierType = identifiers[0].IdentifierType;
					entityInstance = this.BdcEntity.FindSpecific(new Identity(BdcClientUtil.ChangeValueType(pe.DisplayText, identifierType, CultureInfo.CurrentCulture)), this.SystemInstance);
					flag = true;
					this.CurrentMatches.Add(entityInstance);
				}
				catch (AuthenticationException ex4)
				{
					ULS.SendTraceTag(1701476401U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: AuthenticationException occurred while calling FindSpecific: " + ex4.ToString());
					flag2 = true;
					ex = ex4;
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(892498543U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling FindSpecific: " + ex5.ToString());
				}
			}
			if (entityInstance == null && !flag2)
			{
				IFilterCollection defaultFinderFilters = this.BdcEntity.GetDefaultFinderFilters();
				foreach (IFilter filter in defaultFinderFilters)
				{
					FilterBase filterBase = (FilterBase)filter;
					if (BdcClientUtil.FilterIsComparisonEqualsFilter(filterBase) && filterBase.FilterDescriptor.GetProperties().ContainsKey("UsedForDisambiguation"))
					{
						try
						{
							ComparisonFilter comparisonFilter = (ComparisonFilter)filterBase;
							object value = comparisonFilter.Value;
							comparisonFilter.Value = BdcClientUtil.ChangeValueType(pe.DisplayText, comparisonFilter.GetValueType(), CultureInfo.CurrentCulture);
							this.TryFindFiltered(defaultFinderFilters, out flag2, out ex);
							comparisonFilter.Value = value;
						}
						catch (FormatException)
						{
						}
					}
				}
				if (1 == this.CurrentMatches.Count)
				{
					entityInstance = this.CurrentMatches[0];
				}
			}
			if (entityInstance == null && !flag2)
			{
				IFilterCollection filterCollection = this.BdcEntity.GetDefaultFinderFilters();
				int count = filterCollection.Count;
				for (int i = 0; i < count; i++)
				{
					filterCollection = this.BdcEntity.GetDefaultFinderFilters();
					IFilter filter2 = filterCollection[i];
					if (filter2 is WildcardFilter && filter2.FilterDescriptor.GetProperties().ContainsKey("UsedForDisambiguation"))
					{
						string text = "*";
						WildcardFilter wildcardFilter = (WildcardFilter)filter2;
						wildcardFilter.SystemIndependentValue = text + pe.DisplayText + text;
						this.TryFindFiltered(filterCollection, out flag2, out ex);
					}
				}
				if (1 == this.CurrentMatches.Count)
				{
					entityInstance = this.CurrentMatches[0];
				}
			}
			if (flag2)
			{
				pe.IsResolved = false;
				this.itemPickerErrorMessage = BdcClientUtil.GetAccessDeniedErrorString(ex, true, false, true);
				return pe;
			}
			if (this.CurrentMatches.Count > 1)
			{
				pe.Description = SPResource.GetString("BusinessDataItemPicker_MultipleMatches_Text", new object[0]);
			}
			if (this.CurrentMatches.Count == 0)
			{
				pe.Description = SPResource.GetString("BusinessDataItemPicker_NoMatches_Text", new object[0]);
			}
			try
			{
				pe = this.EntityInstanceToPickerEntity(entityInstance, pe, flag);
			}
			catch (ArgumentException ex6)
			{
				ULS.SendTraceTag(1667838328U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling EntityInstanceToPickerEntity: " + ex6.ToString());
				pe.IsResolved = false;
				pe.Description = ex6.Message;
			}
			return pe;
		}

		// Token: 0x0601FD01 RID: 130305 RVA: 0x00B06304 File Offset: 0x00B04504
		private void TryFindFiltered(IFilterCollection fc, out bool isAuthenticationFailure, out AuthenticationException authenticationException)
		{
			isAuthenticationFailure = false;
			authenticationException = null;
			IEntityInstanceEnumerator entityInstanceEnumerator = null;
			try
			{
				try
				{
					entityInstanceEnumerator = this.BdcEntity.FindFiltered(fc, this.SystemInstance);
				}
				catch (AuthenticationException ex)
				{
					ULS.SendTraceTag(1701476402U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: AuthenticationException occurred while calling FindFiltered: " + ex.ToString());
					isAuthenticationFailure = true;
					authenticationException = ex;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(892498547U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "ItemPicker: Exception occurred while calling FindFiltered: " + ex2.ToString());
				}
				if (entityInstanceEnumerator != null)
				{
					while (entityInstanceEnumerator.MoveNext())
					{
						IEntityInstance entityInstance = entityInstanceEnumerator.Current;
						this.CurrentMatches.Add(entityInstance);
					}
				}
			}
			finally
			{
				if (entityInstanceEnumerator != null)
				{
					entityInstanceEnumerator.Close();
				}
			}
		}

		// Token: 0x0601FD02 RID: 130306 RVA: 0x00B063D0 File Offset: 0x00B045D0
		private PickerEntity EntityInstanceToPickerEntity(IEntityInstance iei, PickerEntity pe, bool isSpecificInstance)
		{
			pe.IsResolved = iei != null;
			if (iei != null)
			{
				IList<object> identifierValues = iei.GetIdentity().GetIdentifierValues();
				object[] array = new object[identifierValues.Count];
				identifierValues.CopyTo(array, 0);
				pe.Key = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
				if (!isSpecificInstance)
				{
					iei = this.BdcEntity.FindSpecific(new Identity(array), this.SystemInstance);
				}
				IEntity entity = iei.Entity;
				string text = null;
				bool flag = false;
				if (!string.IsNullOrEmpty(this.PrimaryColumnName))
				{
					ITypeDescriptor defaultSpecificFinderViewTypeDescriptor = this.GetDefaultSpecificFinderViewTypeDescriptor(entity, this.PrimaryColumnName);
					string name = defaultSpecificFinderViewTypeDescriptor.Name;
					text = ((iei[Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(name)] != null) ? Convert.ToString(BdcClientUtil.IfDateTimeConvertToString(iei.GetFormatted(name)), CultureInfo.CurrentCulture) : null);
					flag = defaultSpecificFinderViewTypeDescriptor.GetParentTypeDescriptor().GetProperties().ContainsKey("ComplexFormatting");
				}
				else
				{
					object[] identifierValues2 = iei.GetIdentity().GetIdentifierValues();
					if (identifierValues2 != null && identifierValues2.Length > 0)
					{
						text = BdcClientUtil.ChangeType(BdcClientUtil.IfDateTimeConvertToString(identifierValues2[0]), typeof(string), CultureInfo.CurrentCulture) as string;
					}
				}
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("BusinessDataItemPicker_Blank_Text", new object[0]);
				}
				pe.DisplayText = text;
				if (!string.IsNullOrEmpty(this.PrimaryColumnName))
				{
					this.SetEntityData(pe.EntityData, iei, this.PrimaryColumnName, flag);
				}
				foreach (string text2 in this.GetSecondaryColumnNames())
				{
					if (!string.IsNullOrEmpty(text2))
					{
						this.SetEntityData(pe.EntityData, iei, text2, flag);
					}
				}
			}
			return pe;
		}

		// Token: 0x0601FD03 RID: 130307 RVA: 0x00B06568 File Offset: 0x00B04768
		protected override void OnEntityDeserialized(PickerEntity entity)
		{
			if (this.PreserveComplexTypes && entity.EntityData != null)
			{
				Dictionary<string, object> dictionary = null;
				foreach (object obj in entity.EntityData)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string text = (string)dictionaryEntry.Key;
					if (text.StartsWith("_", StringComparison.Ordinal))
					{
						if (dictionary == null)
						{
							dictionary = new Dictionary<string, object>();
						}
						dictionary[text.Substring(1)] = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.DecodeEntityInstanceId((string)dictionaryEntry.Value);
					}
				}
				if (dictionary != null)
				{
					foreach (KeyValuePair<string, object> keyValuePair in dictionary)
					{
						entity.EntityData[keyValuePair.Key] = keyValuePair.Value;
					}
				}
			}
			base.OnEntityDeserialized(entity);
		}

		// Token: 0x0601FD04 RID: 130308 RVA: 0x00B06678 File Offset: 0x00B04878
		protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
		{
			if (this.CurrentMatches == null || this.CurrentMatches.Count == 0)
			{
				return null;
			}
			PickerEntity[] array = new PickerEntity[this.CurrentMatches.Count];
			for (int i = 0; i < this.CurrentMatches.Count; i++)
			{
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.IsResolved = true;
				array[i] = this.EntityInstanceToPickerEntity(this.CurrentMatches[i], pickerEntity, false);
			}
			return array;
		}

		// Token: 0x0601FD05 RID: 130309 RVA: 0x00B066E8 File Offset: 0x00B048E8
		private void SetEntityData(Hashtable entityData, IEntityInstance iei, string columnName, bool hasComplexFormatting)
		{
			ITypeDescriptor defaultSpecificFinderViewTypeDescriptor = this.GetDefaultSpecificFinderViewTypeDescriptor(iei.Entity, columnName);
			object obj = null;
			if (defaultSpecificFinderViewTypeDescriptor != null)
			{
				string name = defaultSpecificFinderViewTypeDescriptor.Name;
				if (hasComplexFormatting && defaultSpecificFinderViewTypeDescriptor.GetProperties().ContainsKey("FormatString"))
				{
					if (this.PreserveComplexTypes)
					{
						obj = iei[Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(name)];
						entityData["_" + columnName] = Microsoft.SharePoint.BusinessData.Infrastructure.EntityInstanceIdEncoder.EncodeEntityInstanceId(new object[] { obj });
					}
					else
					{
						obj = iei.GetFormatted(name);
					}
				}
				else
				{
					obj = iei[Microsoft.BusinessData.Infrastructure.Util.EscapeDotNotationPath(name)];
				}
			}
			entityData[columnName] = BdcClientUtil.IfDateTimeConvertToString(obj);
		}

		// Token: 0x0601FD06 RID: 130310 RVA: 0x00B06784 File Offset: 0x00B04984
		public void LoadExternalSpanData(string spanData)
		{
			this.EnsureChildControls();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection.Add("EntityEditor_SkipCallbackScriptRegistration", "true");
			this.HiddenSpanData.Value = spanData;
			this.LoadPostData("EntityEditor_SkipCallbackScriptRegistration", nameValueCollection);
		}

		// Token: 0x0601FD07 RID: 130311 RVA: 0x00B067C6 File Offset: 0x00B049C6
		public void ShowCannotBeBlankError(string errorMessage)
		{
			base.CannotBeBlankErrorMessage = errorMessage;
		}

		// Token: 0x0601FD08 RID: 130312 RVA: 0x00B067CF File Offset: 0x00B049CF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerLoad(EventArgs e)
		{
			this.OnLoad(e);
		}

		// Token: 0x0601FD09 RID: 130313 RVA: 0x00B067D8 File Offset: 0x00B049D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDesignerEventAccessor.OnDesignerPreRender(EventArgs e)
		{
			this.OnPreRender(e);
		}

		// Token: 0x04019F90 RID: 106384
		internal const string SystemParamName = "System";

		// Token: 0x04019F91 RID: 106385
		internal const string EntityParamName = "Entity";

		// Token: 0x04019F92 RID: 106386
		internal const string IdColumnParamName = "IdColumn";

		// Token: 0x04019F93 RID: 106387
		internal const string PrimaryColumnParamName = "PrimaryColumn";

		// Token: 0x04019F94 RID: 106388
		internal const string SecondaryColumnsParamName = "SecondaryColumns";

		// Token: 0x04019F95 RID: 106389
		internal const string UsedForDisambiguationPropertyName = "UsedForDisambiguation";

		// Token: 0x04019F96 RID: 106390
		private List<IEntityInstance> CurrentMatches;

		// Token: 0x04019F97 RID: 106391
		private bool preserveComplexTypes;

		// Token: 0x04019F98 RID: 106392
		private ItemPickerExtendedData extendedData;

		// Token: 0x04019F99 RID: 106393
		private string itemPickerErrorMessage;

		// Token: 0x04019F9A RID: 106394
		private IMetadataCatalog metadataCatalog;

		// Token: 0x04019F9B RID: 106395
		private ILobSystemInstance lobSystemInstance;

		// Token: 0x04019F9C RID: 106396
		private IEntity bdcEntity;
	}
}
