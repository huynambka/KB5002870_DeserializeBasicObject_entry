using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200355E RID: 13662
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EntityPicker : EntityEditorWithPicker
	{
		// Token: 0x0601FCA8 RID: 130216 RVA: 0x00B02834 File Offset: 0x00B00A34
		public EntityPicker()
		{
			char[] array = new char[1];
			base.EntitySeparators = array;
			base.MultiSelect = false;
			base.PickerDialogType = typeof(EntityPickerDialog);
			this.EntityPickerExtendedData = new EntityPickerExtendedData();
			string text = "/" + SPUtility.ContextLayoutsFolder + "/images/";
			base.CheckButtonImageName = text + "EntityResolver.png";
			this.BrowseButtonImageName = text + "EntityPicker.png";
			this.DisabledCheckNamesButtonImageName = text + "DisEntityResolver.png";
			this.DisabledBrowseButtonImageName = text + "DisEntityPicker.png";
			this.DialogImage = text + "bizpicker.gif";
			base.Title = SPResource.GetString("BusinessDataEntityPicker_PickerTextBoxToolTip", new object[0]);
			this.DialogTitle = SPResource.GetString("BusinessDataEntityPicker_PickerDialogTitle", new object[0]);
			base.ShowEntityDisplayTextInTextBox = true;
			base.ShowErrorPlaceHolder = false;
		}

		// Token: 0x0601FCA9 RID: 130217 RVA: 0x00B02942 File Offset: 0x00B00B42
		protected override void CreateChildControls()
		{
			base.ClearChildViewState();
			base.CreateChildControls();
			this.downlevelentitykey = new HtmlInputHidden();
			this.downlevelentitykey.ID = "downlevelentitykey";
			this.Controls.Add(this.downlevelentitykey);
		}

		// Token: 0x0601FCAA RID: 130218 RVA: 0x00B0297C File Offset: 0x00B00B7C
		protected override void OnPreRender(EventArgs e)
		{
			CssRegistration.Register(this, "Themable/layouts.css");
			base.OnPreRender(e);
			if (base.IsBrowseButtonEnabled)
			{
				base.Attributes["onmodaldialogclose"] = string.Format("{{ var browseElement = document.getElementById('{0}'); browseElement && browseElement.focus(); }}", base.BrowseButtonAbsoluteId);
			}
		}

		// Token: 0x0601FCAB RID: 130219 RVA: 0x00B029B8 File Offset: 0x00B00BB8
		public void AddBdcAccessorMatchValidator(BdcAccessor.Validator validator)
		{
			this.bdcAccessor.AddMatchValidator(validator);
			EntityPickerExtendedData entityPickerExtendedData = this.EntityPickerExtendedData;
			if (entityPickerExtendedData == null)
			{
				entityPickerExtendedData = new EntityPickerExtendedData();
			}
			entityPickerExtendedData.Validators.Add(validator);
			this.EntityPickerExtendedData = entityPickerExtendedData;
		}

		// Token: 0x1700A350 RID: 41808
		// (get) Token: 0x0601FCAC RID: 130220 RVA: 0x00B029F4 File Offset: 0x00B00BF4
		public override string CheckItemToolTip
		{
			get
			{
				return SPResource.GetString("BusinessDataEntityPicker_ResolveButtonToolTip", new object[0]);
			}
		}

		// Token: 0x1700A351 RID: 41809
		// (get) Token: 0x0601FCAD RID: 130221 RVA: 0x00B02A06 File Offset: 0x00B00C06
		public override string BrowseButtonToolTip
		{
			get
			{
				return SPResource.GetString("BusinessDataEntityPicker_BrowseButtonToolTip", new object[0]);
			}
		}

		// Token: 0x1700A352 RID: 41810
		// (get) Token: 0x0601FCAE RID: 130222 RVA: 0x00B02A18 File Offset: 0x00B00C18
		public override string MoreItemsText
		{
			get
			{
				return SPResource.GetString("BusinessDataEntityPicker_DisambiguationPopup_MoreItems", new object[0]);
			}
		}

		// Token: 0x1700A353 RID: 41811
		// (get) Token: 0x0601FCAF RID: 130223 RVA: 0x00B02A2A File Offset: 0x00B00C2A
		public override string NoMatchesText
		{
			get
			{
				return SPResource.GetString("BusinessDataEntityPicker_DisambiguationPopup_NoMatchingItems", new object[0]);
			}
		}

		// Token: 0x1700A354 RID: 41812
		// (get) Token: 0x0601FCB0 RID: 130224 RVA: 0x00B02A3C File Offset: 0x00B00C3C
		// (set) Token: 0x0601FCB1 RID: 130225 RVA: 0x00B02AE4 File Offset: 0x00B00CE4
		public Pair<ILobSystemInstance, IEntity> PickedValue
		{
			get
			{
				string text = null;
				if (base.ResolvedEntities != null && base.ResolvedEntities.Count > 0)
				{
					text = ((PickerEntity)base.ResolvedEntities[0]).Key;
				}
				Pair<ILobSystemInstance, IEntity> pair;
				if (text == this.cacheKey)
				{
					pair = this.cachedPickedValue;
				}
				else
				{
					if (text != null)
					{
						string[] array = BdcClientUtil.SplitStrings(text);
						string text2 = array[0];
						string text3 = array[1];
						string text4 = array[2];
						IEntity entity = null;
						ILobSystemInstance lobSystemInstance = BdcClientUtil.GetLobSystemInstance(BdcClientUtil.MetadataCatalog, text4, text3, text2, out entity);
						pair = new Pair<ILobSystemInstance, IEntity>(lobSystemInstance, entity);
					}
					else
					{
						pair = default(Pair<ILobSystemInstance, IEntity>);
					}
					this.cachedPickedValue = pair;
					this.cacheKey = text;
				}
				return pair;
			}
			set
			{
				if (value.IsEmpty)
				{
					throw new ArgumentException("value");
				}
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.Key = BdcClientUtil.CombineStrings(new string[]
				{
					value.First.Name,
					value.Second.Name,
					value.Second.Namespace
				});
				pickerEntity.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text", new object[0]), new object[]
				{
					BdcClientUtil.GetLocalizedName(value.Second),
					BdcClientUtil.GetLocalizedName(value.First)
				});
				pickerEntity.IsResolved = true;
				base.UpdateEntities(new ArrayList { pickerEntity });
				this.cacheKey = null;
			}
		}

		// Token: 0x0601FCB2 RID: 130226 RVA: 0x00B02BB4 File Offset: 0x00B00DB4
		public override void Validate()
		{
			base.Validate();
			if (!base.IsValid)
			{
				if (base.Entities.Count == 0 && !base.AllowEmpty)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_MissingRequiredField", new object[0]);
					return;
				}
				if (this.PreferContentEditableDiv)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_NoExactMatch_IE", new object[0]);
					return;
				}
				if (base.UseContentEditableControl)
				{
					base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_NoExactMatch_IE", new object[0]);
					return;
				}
				base.ErrorMessage = SPResource.GetString("BusinessDataEntityPicker_NoExactMatch", new object[0]);
			}
		}

		// Token: 0x0601FCB3 RID: 130227 RVA: 0x00B02C54 File Offset: 0x00B00E54
		public override PickerEntity ValidateEntity(PickerEntity pickerEntityNeedingValidation)
		{
			if (!pickerEntityNeedingValidation.IsResolved)
			{
				if (!string.IsNullOrEmpty(pickerEntityNeedingValidation.Key) && pickerEntityNeedingValidation.Key.Equals(pickerEntityNeedingValidation.DisplayText))
				{
					try
					{
						string[] array = BdcClientUtil.SplitStrings(pickerEntityNeedingValidation.Key);
						if (array.Length == 3)
						{
							string text = array[0];
							string text2 = array[1];
							string text3 = array[2];
							IEntity entity = null;
							ILobSystemInstance lobSystemInstance = BdcClientUtil.GetLobSystemInstance(BdcClientUtil.MetadataCatalog, text3, text2, text, out entity);
							pickerEntityNeedingValidation.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text", new object[0]), new object[]
							{
								BdcClientUtil.GetLocalizedName(entity),
								BdcClientUtil.GetLocalizedName(lobSystemInstance)
							});
							pickerEntityNeedingValidation.IsResolved = true;
							return pickerEntityNeedingValidation;
						}
					}
					catch
					{
					}
				}
				bool flag = false;
				this.currentEntityMatches = this.bdcAccessor.FindMatching(pickerEntityNeedingValidation.DisplayText, out flag);
				if (flag)
				{
					pickerEntityNeedingValidation.Description = SPResource.GetString("BusinessDataEntityPicker_TooManyMatches_HoverOverRedUnderlinedText", new object[0]);
				}
				else if (this.currentEntityMatches.Count > 1)
				{
					pickerEntityNeedingValidation.Description = SPResource.GetString("BusinessDataEntityPicker_MultipleMatches_HoverOverRedUnderlinesText", new object[0]);
				}
				else if (this.currentEntityMatches.Count == 0)
				{
					pickerEntityNeedingValidation.Description = SPResource.GetString("BusinessDataEntityPicker_NoMatches_HoverOverRedUnderlinedText", new object[0]);
				}
				else if (this.currentEntityMatches.Count == 1)
				{
					pickerEntityNeedingValidation.IsResolved = true;
					pickerEntityNeedingValidation.Key = BdcClientUtil.CombineStrings(new string[]
					{
						this.currentEntityMatches[0].First.Name,
						this.currentEntityMatches[0].Second.Name,
						this.currentEntityMatches[0].Second.Namespace
					});
					pickerEntityNeedingValidation.DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text", new object[0]), new object[]
					{
						BdcClientUtil.GetLocalizedName(this.currentEntityMatches[0].Second),
						BdcClientUtil.GetLocalizedName(this.currentEntityMatches[0].First)
					});
				}
			}
			return pickerEntityNeedingValidation;
		}

		// Token: 0x0601FCB4 RID: 130228 RVA: 0x00B02EA8 File Offset: 0x00B010A8
		protected override PickerEntity[] ResolveErrorBySearch(string unresolvedText)
		{
			if (this.currentEntityMatches.Count == 0 || string.IsNullOrEmpty(unresolvedText))
			{
				return null;
			}
			PickerEntity[] array = new PickerEntity[this.currentEntityMatches.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PickerEntity
				{
					IsResolved = true,
					Key = BdcClientUtil.CombineStrings(new string[]
					{
						this.currentEntityMatches[i].First.Name,
						this.currentEntityMatches[i].Second.Name,
						this.currentEntityMatches[i].Second.Namespace
					}),
					DisplayText = string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BusinessDataFieldEditor_EntityAndSystemFormatString_Text", new object[0]), new object[]
					{
						BdcClientUtil.GetLocalizedName(this.currentEntityMatches[i].Second),
						BdcClientUtil.GetLocalizedName(this.currentEntityMatches[i].First)
					})
				};
			}
			return array;
		}

		// Token: 0x1700A355 RID: 41813
		// (get) Token: 0x0601FCB5 RID: 130229 RVA: 0x00B02FD4 File Offset: 0x00B011D4
		// (set) Token: 0x0601FCB6 RID: 130230 RVA: 0x00B0307C File Offset: 0x00B0127C
		internal EntityPickerExtendedData EntityPickerExtendedData
		{
			get
			{
				if (base.CustomProperty == null)
				{
					throw new InvalidOperationException();
				}
				byte[] array = Convert.FromBase64String(base.CustomProperty);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				EntityPickerExtendedData entityPickerExtendedData = null;
				using (MemoryStream memoryStream = new MemoryStream(array))
				{
					Type[] array2 = new Type[] { typeof(EntityPickerExtendedData) };
					if (!SafeSerialization.IsSafeBinaryFormatterStreamWithAllowList(memoryStream, array2, false, null, "EntityPickerExtendedData"))
					{
						throw new InvalidOperationException();
					}
					binaryFormatter.Binder = new SafeSerialization.ValidatingBinder(new SafeSerialization.AllowList(array2), false, null);
					entityPickerExtendedData = (EntityPickerExtendedData)binaryFormatter.Deserialize(memoryStream);
				}
				return entityPickerExtendedData;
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

		// Token: 0x04019F66 RID: 106342
		internal static uint MatchLimit = 100U;

		// Token: 0x04019F67 RID: 106343
		private IList<Pair<ILobSystemInstance, IEntity>> currentEntityMatches = new List<Pair<ILobSystemInstance, IEntity>>();

		// Token: 0x04019F68 RID: 106344
		private BdcAccessor bdcAccessor = new BdcAccessor(EntityPicker.MatchLimit);

		// Token: 0x04019F69 RID: 106345
		private HtmlInputHidden downlevelentitykey;

		// Token: 0x04019F6A RID: 106346
		private string cacheKey;

		// Token: 0x04019F6B RID: 106347
		private Pair<ILobSystemInstance, IEntity> cachedPickedValue = default(Pair<ILobSystemInstance, IEntity>);
	}
}
