using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D61 RID: 3425
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EntityEditor : WebControl, IValidator, INamingContainer, ICallbackEventHandler, IPostBackDataHandler
	{
		// Token: 0x17002C11 RID: 11281
		// (get) Token: 0x060092E8 RID: 37608 RVA: 0x003F1E9C File Offset: 0x003F009C
		// (set) Token: 0x060092E9 RID: 37609 RVA: 0x003F1EA4 File Offset: 0x003F00A4
		protected TextBox DownLevelTextBox
		{
			get
			{
				return this.m_DownLevelTextBox;
			}
			set
			{
				this.m_DownLevelTextBox = value;
			}
		}

		// Token: 0x17002C12 RID: 11282
		// (get) Token: 0x060092EA RID: 37610 RVA: 0x003F1EAD File Offset: 0x003F00AD
		// (set) Token: 0x060092EB RID: 37611 RVA: 0x003F1EB5 File Offset: 0x003F00B5
		protected HtmlGenericControl UpLevelDiv
		{
			get
			{
				return this.m_UpLevelDiv;
			}
			set
			{
				this.m_UpLevelDiv = value;
			}
		}

		// Token: 0x060092EC RID: 37612 RVA: 0x003F1EC0 File Offset: 0x003F00C0
		public EntityEditor()
		{
			this.PreferContentEditableDiv = this.IsV4Plus();
		}

		// Token: 0x17002C13 RID: 11283
		// (get) Token: 0x060092ED RID: 37613 RVA: 0x003F1F36 File Offset: 0x003F0136
		// (set) Token: 0x060092EE RID: 37614 RVA: 0x003F1F3E File Offset: 0x003F013E
		public string OnValueChangedClientScript
		{
			get
			{
				return this.onValueChangedClientScript;
			}
			set
			{
				this.onValueChangedClientScript = value;
			}
		}

		// Token: 0x17002C14 RID: 11284
		// (get) Token: 0x060092EF RID: 37615 RVA: 0x003F1F47 File Offset: 0x003F0147
		// (set) Token: 0x060092F0 RID: 37616 RVA: 0x003F1F4F File Offset: 0x003F014F
		public PickerDialog PickerDialog
		{
			get
			{
				return this.DialogControl;
			}
			set
			{
				this.DialogControl = value;
			}
		}

		// Token: 0x17002C15 RID: 11285
		// (get) Token: 0x060092F1 RID: 37617 RVA: 0x003F1F58 File Offset: 0x003F0158
		protected bool Validated
		{
			get
			{
				return this.m_Validated;
			}
		}

		// Token: 0x17002C16 RID: 11286
		// (get) Token: 0x060092F2 RID: 37618 RVA: 0x003F1F60 File Offset: 0x003F0160
		// (set) Token: 0x060092F3 RID: 37619 RVA: 0x003F1F63 File Offset: 0x003F0163
		public override short TabIndex
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return -1;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.InternalTabIndex = value;
			}
		}

		// Token: 0x17002C17 RID: 11287
		// (get) Token: 0x060092F4 RID: 37620 RVA: 0x003F1F6C File Offset: 0x003F016C
		// (set) Token: 0x060092F5 RID: 37621 RVA: 0x003F1F97 File Offset: 0x003F0197
		public bool IsChanged
		{
			get
			{
				return this.ViewState["ISCHANGED"] != null && (bool)this.ViewState["ISCHANGED"];
			}
			set
			{
				this.ViewState["ISCHANGED"] = value;
			}
		}

		// Token: 0x17002C18 RID: 11288
		// (get) Token: 0x060092F6 RID: 37622 RVA: 0x003F1FB0 File Offset: 0x003F01B0
		// (set) Token: 0x060092F7 RID: 37623 RVA: 0x003F1FD9 File Offset: 0x003F01D9
		public bool AllowEmpty
		{
			get
			{
				object obj = this.ViewState["AllowEmpty"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["AllowEmpty"] = value;
			}
		}

		// Token: 0x17002C19 RID: 11289
		// (get) Token: 0x060092F8 RID: 37624 RVA: 0x003F1FF4 File Offset: 0x003F01F4
		// (set) Token: 0x060092F9 RID: 37625 RVA: 0x003F2040 File Offset: 0x003F0240
		public bool ValidatorEnabled
		{
			get
			{
				if (this.ViewState["ValidatorEnabled"] == null)
				{
					this.ViewState["ValidatorEnabled"] = false;
					return false;
				}
				return (bool)this.ViewState["ValidatorEnabled"];
			}
			set
			{
				this.ViewState["ValidatorEnabled"] = value;
			}
		}

		// Token: 0x17002C1A RID: 11290
		// (get) Token: 0x060092FA RID: 37626 RVA: 0x003F2058 File Offset: 0x003F0258
		// (set) Token: 0x060092FB RID: 37627 RVA: 0x003F2060 File Offset: 0x003F0260
		public bool AutoPostBack
		{
			get
			{
				return this.autoPostBack;
			}
			set
			{
				this.autoPostBack = value;
			}
		}

		// Token: 0x17002C1B RID: 11291
		// (get) Token: 0x060092FC RID: 37628 RVA: 0x003F206C File Offset: 0x003F026C
		// (set) Token: 0x060092FD RID: 37629 RVA: 0x003F20B6 File Offset: 0x003F02B6
		public int MaximumHeight
		{
			get
			{
				int num;
				if (this.ViewState["MAXHEIGHT"] == null)
				{
					num = 3;
				}
				else
				{
					num = (int)this.ViewState["MAXHEIGHT"];
				}
				if (num < this.Rows)
				{
					return this.Rows;
				}
				return num;
			}
			set
			{
				this.ViewState["MAXHEIGHT"] = value;
			}
		}

		// Token: 0x17002C1C RID: 11292
		// (get) Token: 0x060092FE RID: 37630 RVA: 0x003F20CE File Offset: 0x003F02CE
		protected virtual int DefaultRows
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17002C1D RID: 11293
		// (get) Token: 0x060092FF RID: 37631 RVA: 0x003F20D4 File Offset: 0x003F02D4
		// (set) Token: 0x06009300 RID: 37632 RVA: 0x003F2102 File Offset: 0x003F0302
		public int Rows
		{
			get
			{
				object obj = this.ViewState["ROWS"];
				if (obj == null)
				{
					return this.DefaultRows;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["ROWS"] = value;
			}
		}

		// Token: 0x17002C1E RID: 11294
		// (get) Token: 0x06009301 RID: 37633 RVA: 0x003F211A File Offset: 0x003F031A
		// (set) Token: 0x06009302 RID: 37634 RVA: 0x003F2145 File Offset: 0x003F0345
		public bool MultiSelect
		{
			get
			{
				return this.ViewState["MULTISELECT"] == null || (bool)this.ViewState["MULTISELECT"];
			}
			set
			{
				this.ViewState["MULTISELECT"] = value;
			}
		}

		// Token: 0x17002C1F RID: 11295
		// (get) Token: 0x06009303 RID: 37635 RVA: 0x003F2160 File Offset: 0x003F0360
		// (set) Token: 0x06009304 RID: 37636 RVA: 0x003F2193 File Offset: 0x003F0393
		public bool ShowEntityDisplayTextInTextBox
		{
			get
			{
				if (this.MultiSelect)
				{
					return false;
				}
				object obj = this.ViewState["ShowEntityDisplayTextInTextBox"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["ShowEntityDisplayTextInTextBox"] = value;
			}
		}

		// Token: 0x17002C20 RID: 11296
		// (get) Token: 0x06009305 RID: 37637 RVA: 0x003F21AB File Offset: 0x003F03AB
		protected virtual int DefaultMaximumEntities
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17002C21 RID: 11297
		// (get) Token: 0x06009306 RID: 37638 RVA: 0x003F21B0 File Offset: 0x003F03B0
		// (set) Token: 0x06009307 RID: 37639 RVA: 0x003F21DE File Offset: 0x003F03DE
		public int MaximumEntities
		{
			get
			{
				object obj = this.ViewState["MaximumEntities"];
				if (obj == null)
				{
					return this.DefaultMaximumEntities;
				}
				return (int)obj;
			}
			set
			{
				this.ViewState["MaximumEntities"] = value;
			}
		}

		// Token: 0x17002C22 RID: 11298
		// (get) Token: 0x06009308 RID: 37640 RVA: 0x003F21F6 File Offset: 0x003F03F6
		// (set) Token: 0x06009309 RID: 37641 RVA: 0x003F2225 File Offset: 0x003F0425
		public string CustomProperty
		{
			get
			{
				if (this.ViewState["CUSTOMPROPERTY"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["CUSTOMPROPERTY"];
			}
			set
			{
				this.ViewState["CUSTOMPROPERTY"] = value;
			}
		}

		// Token: 0x17002C23 RID: 11299
		// (get) Token: 0x0600930A RID: 37642 RVA: 0x003F2238 File Offset: 0x003F0438
		// (set) Token: 0x0600930B RID: 37643 RVA: 0x003F2272 File Offset: 0x003F0472
		public string Title
		{
			get
			{
				if (this.ViewState["TITLE"] == null)
				{
					return SPResource.GetString("PickerDefaultTitle", new object[0]);
				}
				return (string)this.ViewState["TITLE"];
			}
			set
			{
				this.ViewState["TITLE"] = value;
			}
		}

		// Token: 0x17002C24 RID: 11300
		// (get) Token: 0x0600930C RID: 37644 RVA: 0x003F2285 File Offset: 0x003F0485
		// (set) Token: 0x0600930D RID: 37645 RVA: 0x003F228D File Offset: 0x003F048D
		public bool ShowDataValidationErrorBorder
		{
			get
			{
				return this.showDataValidationErrorBorder;
			}
			set
			{
				this.showDataValidationErrorBorder = value;
			}
		}

		// Token: 0x17002C25 RID: 11301
		// (get) Token: 0x0600930E RID: 37646 RVA: 0x003F2296 File Offset: 0x003F0496
		// (set) Token: 0x0600930F RID: 37647 RVA: 0x003F229E File Offset: 0x003F049E
		public virtual bool PreferContentEditableDiv
		{
			get
			{
				return this.preferContentEditableDiv;
			}
			set
			{
				this.preferContentEditableDiv = value;
			}
		}

		// Token: 0x17002C26 RID: 11302
		// (get) Token: 0x06009310 RID: 37648 RVA: 0x003F22A8 File Offset: 0x003F04A8
		// (set) Token: 0x06009311 RID: 37649 RVA: 0x003F22C0 File Offset: 0x003F04C0
		[Obsolete("Use EntitySeparators instead.")]
		public char EntitySeparator
		{
			get
			{
				char[] entitySeparators = this.EntitySeparators;
				return entitySeparators[0];
			}
			set
			{
				this.EntitySeparators = new char[] { value };
			}
		}

		// Token: 0x06009312 RID: 37650 RVA: 0x003F22DF File Offset: 0x003F04DF
		public static char[] GetStandardEntitySeparatorCharArray()
		{
			return EntityEditor.ms_EntitySeparatorCharArray;
		}

		// Token: 0x17002C27 RID: 11303
		// (get) Token: 0x06009313 RID: 37651 RVA: 0x003F22E8 File Offset: 0x003F04E8
		// (set) Token: 0x06009314 RID: 37652 RVA: 0x003F2315 File Offset: 0x003F0515
		public char[] EntitySeparators
		{
			get
			{
				char[] array = this.ViewState["ENTITYSEPARATOR"] as char[];
				if (array != null)
				{
					return array;
				}
				return EntityEditor.GetStandardEntitySeparatorCharArray();
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("value");
				}
				this.ViewState["ENTITYSEPARATOR"] = value;
			}
		}

		// Token: 0x17002C28 RID: 11304
		// (get) Token: 0x06009315 RID: 37653 RVA: 0x003F233B File Offset: 0x003F053B
		// (set) Token: 0x06009316 RID: 37654 RVA: 0x003F2366 File Offset: 0x003F0566
		public bool AllowTypeIn
		{
			get
			{
				return this.ViewState["ALLOWTYPEIN"] == null || (bool)this.ViewState["ALLOWTYPEIN"];
			}
			set
			{
				this.ViewState["ALLOWTYPEIN"] = value;
			}
		}

		// Token: 0x17002C29 RID: 11305
		// (get) Token: 0x06009317 RID: 37655 RVA: 0x003F237E File Offset: 0x003F057E
		// (set) Token: 0x06009318 RID: 37656 RVA: 0x003F23AD File Offset: 0x003F05AD
		public string AfterCallbackClientScript
		{
			get
			{
				if (this.ViewState["AFTERCALLBACKCLIENTSCRIPT"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["AFTERCALLBACKCLIENTSCRIPT"];
			}
			set
			{
				this.ViewState["AFTERCALLBACKCLIENTSCRIPT"] = value;
			}
		}

		// Token: 0x17002C2A RID: 11306
		// (get) Token: 0x06009319 RID: 37657 RVA: 0x003F23C0 File Offset: 0x003F05C0
		public ArrayList Entities
		{
			get
			{
				return this.m_listOrder;
			}
		}

		// Token: 0x0600931A RID: 37658 RVA: 0x003F23C8 File Offset: 0x003F05C8
		public void UpdateEntities(ArrayList list)
		{
			this.m_listOrderTemp.Clear();
			this.m_entityHashTemp.Clear();
			if (list != null)
			{
				foreach (object obj in list)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					if (pickerEntity != null)
					{
						string text = EntityEditor.StrEatUpNbsp(pickerEntity.Key.Trim());
						if (!string.IsNullOrEmpty(text) && !this.m_entityHashTemp.ContainsKey(pickerEntity.Key))
						{
							this.m_entityHashTemp.Add(pickerEntity.Key, pickerEntity);
							this.m_listOrderTemp.Add(pickerEntity);
						}
					}
				}
			}
			this.m_Validated = false;
			this.Validate();
		}

		// Token: 0x17002C2B RID: 11307
		// (get) Token: 0x0600931B RID: 37659 RVA: 0x003F248C File Offset: 0x003F068C
		public ArrayList ResolvedEntities
		{
			get
			{
				if (this.Entities.Count == 0 && this.m_listOrderTemp.Count != 0)
				{
					this.Validate();
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this.Entities)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					if (pickerEntity.IsResolved)
					{
						arrayList.Add(pickerEntity);
					}
				}
				return arrayList;
			}
		}

		// Token: 0x17002C2C RID: 11308
		// (get) Token: 0x0600931C RID: 37660 RVA: 0x003F2518 File Offset: 0x003F0718
		// (set) Token: 0x0600931D RID: 37661 RVA: 0x003F2541 File Offset: 0x003F0741
		public bool DoEncodeErrorMessage
		{
			get
			{
				object obj = this.ViewState["DOENCODEERRORMESSAGE"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["DOENCODEERRORMESSAGE"] = value;
			}
		}

		// Token: 0x17002C2D RID: 11309
		// (get) Token: 0x0600931E RID: 37662 RVA: 0x003F255C File Offset: 0x003F075C
		// (set) Token: 0x0600931F RID: 37663 RVA: 0x003F2589 File Offset: 0x003F0789
		public string CannotBeBlankErrorMessage
		{
			get
			{
				object obj = this.ViewState["CANNOTBEBLANKERRORMESSAGE"];
				if (obj == null)
				{
					return string.Empty;
				}
				return obj.ToString();
			}
			set
			{
				this.ViewState["CANNOTBEBLANKERRORMESSAGE"] = value;
			}
		}

		// Token: 0x17002C2E RID: 11310
		// (get) Token: 0x06009320 RID: 37664 RVA: 0x003F259C File Offset: 0x003F079C
		// (set) Token: 0x06009321 RID: 37665 RVA: 0x003F25A4 File Offset: 0x003F07A4
		public string ErrorMessage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_strErrorMessage;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.m_strErrorMessage = value;
			}
		}

		// Token: 0x17002C2F RID: 11311
		// (get) Token: 0x06009322 RID: 37666 RVA: 0x003F25AD File Offset: 0x003F07AD
		// (set) Token: 0x06009323 RID: 37667 RVA: 0x003F25D8 File Offset: 0x003F07D8
		public bool IsValid
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.ViewState["ISVALID"] == null || (bool)this.ViewState["ISVALID"];
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				this.ViewState["ISVALID"] = value;
			}
		}

		// Token: 0x06009324 RID: 37668 RVA: 0x003F25F0 File Offset: 0x003F07F0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void Validate()
		{
			if (this.m_Validated)
			{
				return;
			}
			this.IsValid = true;
			this.m_entityHash = this.m_entityHashTemp;
			this.m_listOrder = this.m_listOrderTemp;
			this.m_Validated = true;
			if (!this.Visible)
			{
				return;
			}
			if (this.MaximumEntities > 0 && this.m_listOrder.Count > this.MaximumEntities)
			{
				this.IsValid = false;
				this.ErrorMessage = SPResource.GetString("PickerSelectTooMany", new object[] { this.MaximumEntities });
				return;
			}
			Hashtable hashtable = new Hashtable();
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.Entities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				PickerEntity pickerEntity2 = pickerEntity;
				try
				{
					using (new SPMonitoredScope("Validate a person or entity", 250U, new ISPScopedPerformanceMonitor[0]))
					{
						pickerEntity2 = this.ValidateEntity(pickerEntity);
						if (this.m_listRevalidation.Contains(pickerEntity) && !pickerEntity2.IsResolved)
						{
							PickerEntity[] array = this.ResolveErrorBySearch(pickerEntity2.Key);
							if (array != null)
							{
								for (int i = 0; i < array.Length; i++)
								{
									if (string.Compare(pickerEntity.Key, array[i].Key, StringComparison.OrdinalIgnoreCase) == 0)
									{
										pickerEntity2 = array[i];
										pickerEntity2.IsResolved = true;
										break;
									}
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(926048823U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error validating entity {0}: {1}.", new object[] { pickerEntity.Key, ex });
				}
				if (!hashtable.ContainsKey(pickerEntity2.Key))
				{
					if (!pickerEntity2.IsResolved)
					{
						this.IsValid = false;
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(", ");
						}
						stringBuilder.Append(pickerEntity2.Key);
					}
					hashtable.Add(pickerEntity2.Key, pickerEntity2);
					arrayList.Add(pickerEntity2);
				}
			}
			if (!this.IsValid)
			{
				this.ErrorMessage = SPResource.GetString("PickerDefaultInvalid", new object[0]);
			}
			if (this.IsValid && this.Entities.Count == 0 && !this.AllowEmpty)
			{
				this.IsValid = false;
				this.ErrorMessage = SPResource.GetString("MissingRequiredField", new object[0]);
			}
			this.m_listOrder = arrayList;
			this.m_entityHash = hashtable;
			if (!this.MultiSelect && this.Entities.Count > 1)
			{
				this.IsValid = false;
				this.ErrorMessage = SPResource.GetString("PickerSingleSelectTooMany", new object[0]);
			}
		}

		// Token: 0x06009325 RID: 37669 RVA: 0x003F28E4 File Offset: 0x003F0AE4
		public virtual PickerEntity ValidateEntity(PickerEntity needsValidation)
		{
			return needsValidation;
		}

		// Token: 0x06009326 RID: 37670 RVA: 0x003F28E7 File Offset: 0x003F0AE7
		protected virtual PickerEntity[] ResolveErrorBySearch(string unresolvedText)
		{
			return null;
		}

		// Token: 0x06009327 RID: 37671 RVA: 0x003F28EA File Offset: 0x003F0AEA
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x06009328 RID: 37672 RVA: 0x003F28EC File Offset: 0x003F0AEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual bool LoadPostData(string postDataKey, NameValueCollection values)
		{
			this.EnsureChildControls();
			string text = EntityEditor.StrEatUpNbsp(this.HiddenSpanData.Value);
			this.IsChanged = this.ParseSpanData(text);
			if (!string.IsNullOrEmpty(text))
			{
				foreach (object obj in this.m_listOrderTemp)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					if (pickerEntity.IsResolved)
					{
						this.m_listRevalidation.Add(pickerEntity);
					}
					pickerEntity.IsResolved = false;
				}
				this.Validate();
				this.m_listRevalidation.Clear();
				bool flag = false;
				if (!string.IsNullOrEmpty(postDataKey) && postDataKey.Equals("EntityEditor_SkipCallbackScriptRegistration", StringComparison.OrdinalIgnoreCase) && values != null && !string.IsNullOrEmpty(values[postDataKey]))
				{
					string text2 = values[postDataKey];
					if (!bool.TryParse(text2, out flag))
					{
						flag = false;
					}
				}
				if (!flag)
				{
					this.RegisterEntityCallbackScript();
				}
			}
			return this.IsChanged;
		}

		// Token: 0x06009329 RID: 37673 RVA: 0x003F29F0 File Offset: 0x003F0BF0
		public static string StrEatUpNbsp(string strIn)
		{
			if (!string.IsNullOrEmpty(strIn))
			{
				string text = strIn.Replace("&nbsp;", "");
				text = text.Replace("&#160;", "");
				text = text.Replace("&nbsp,", "");
				text = text.Replace("&#160,", "");
				text = text.Replace("&nbsp", "");
				return text.Replace("&#160", "");
			}
			return strIn;
		}

		// Token: 0x0600932A RID: 37674 RVA: 0x003F2A70 File Offset: 0x003F0C70
		private bool ParseSpanData(string spans)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionaryEntry[]));
			string text = string.Empty;
			this.m_entityHash.Clear();
			this.m_listOrder.Clear();
			bool flag = false;
			int num = 0;
			int num3;
			for (int i = spans.IndexOf("<SPAN", StringComparison.InvariantCultureIgnoreCase); i > -1; i = spans.IndexOf("<SPAN", num3, StringComparison.InvariantCultureIgnoreCase))
			{
				text = text + this.EntitySeparator + SPHttpUtility.HtmlDecode(spans.Substring(num, i - num).Trim());
				int num2 = spans.IndexOf("<DIV", i, StringComparison.InvariantCultureIgnoreCase);
				if (num2 == -1)
				{
					ULS.SendTraceTag(1731748216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Entity Editor: The following input to be resolved is not in the expected format: {0}", new object[] { spans });
					this.m_entityHashTemp.Clear();
					this.m_listOrderTemp.Clear();
					this.m_Validated = false;
					return true;
				}
				string text2 = spans.Substring(num2);
				string attribute = EntityEditor.GetAttribute("key", text2);
				string attribute2 = EntityEditor.GetAttribute("displaytext", text2);
				string attribute3 = EntityEditor.GetAttribute("description", text2);
				bool flag2 = bool.Parse(EntityEditor.GetAttribute("isresolved", text2));
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.Key = SPHttpUtility.HtmlDecode(attribute);
				pickerEntity.DisplayText = SPHttpUtility.HtmlDecode(attribute2);
				pickerEntity.Description = SPHttpUtility.HtmlDecode(attribute3);
				pickerEntity.IsResolved = flag2;
				num3 = spans.IndexOf("</SPAN>", i, StringComparison.InvariantCultureIgnoreCase) + 7;
				num3 = spans.IndexOf("</SPAN>", num3, StringComparison.InvariantCultureIgnoreCase) + 7;
				pickerEntity.EntityData.Clear();
				int num4 = spans.IndexOf("<DIV", num2 + 4, StringComparison.InvariantCultureIgnoreCase);
				if (num4 < num3 && num4 > -1)
				{
					string text3 = SPHttpUtility.HtmlDecode(EntityEditor.GetAttribute("data", spans.Substring(num4)));
					if (text3.Length != 0)
					{
						DictionaryEntry[] array = (DictionaryEntry[])xmlSerializer.Deserialize(new XmlTextReader(new StringReader(text3))
						{
							DtdProcessing = DtdProcessing.Prohibit
						});
						foreach (DictionaryEntry dictionaryEntry in array)
						{
							pickerEntity.EntityData[dictionaryEntry.Key] = dictionaryEntry.Value;
						}
					}
				}
				if (!this.m_entityHash.ContainsKey(pickerEntity.Key))
				{
					this.OnEntityDeserialized(pickerEntity);
					this.m_entityHash.Add(pickerEntity.Key, pickerEntity);
					object obj = text;
					text = string.Concat(new object[] { obj, this.EntitySeparator, pickerEntity.Key, this.EntitySeparator });
				}
				num = num3;
			}
			text += SPHttpUtility.HtmlDecode(spans.Substring(num).Trim());
			string[] array3;
			if (this.PreferContentEditableDiv)
			{
				if (string.IsNullOrEmpty(this.HiddenSpanData.Value))
				{
					this.UpLevelDiv.InnerHtml = string.Empty;
				}
				array3 = text.Split(this.EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
			}
			else if (this.UseContentEditableControl)
			{
				if (string.IsNullOrEmpty(this.HiddenSpanData.Value))
				{
					this.UpLevelDiv.InnerHtml = string.Empty;
				}
				array3 = text.Split(this.EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
			}
			else
			{
				string text4 = spans;
				if (this.ShowEntityDisplayTextInTextBox && !string.IsNullOrEmpty(this.HiddenEntityDisplayText.Value) && !string.IsNullOrEmpty(this.HiddenEntityKey.Value))
				{
					text4 = spans.Replace(this.HiddenEntityDisplayText.Value, this.HiddenEntityKey.Value);
				}
				array3 = text4.Split(this.EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
			}
			List<PickerEntity> list = PickerEntity.ParseEntitiesFromXml(this.HiddenOriginalEntities.Value);
			Dictionary<string, PickerEntity> dictionary = new Dictionary<string, PickerEntity>();
			foreach (PickerEntity pickerEntity2 in list)
			{
				this.OnEntityDeserialized(pickerEntity2);
				dictionary[pickerEntity2.Key] = pickerEntity2;
			}
			Hashtable hashtable = new Hashtable();
			ArrayList arrayList = new ArrayList();
			foreach (string text5 in array3)
			{
				string text6 = text5.Trim();
				text6 = SPUtility.TrimControls(text6);
				if (text6.Length > 0 && !hashtable.ContainsKey(text6))
				{
					if (!dictionary.ContainsKey(text6))
					{
						flag = true;
					}
					if (!this.m_entityHash.ContainsKey(text6) && dictionary.ContainsKey(text6))
					{
						this.m_entityHash.Add(text6, dictionary[text6]);
					}
					if (!this.m_entityHash.ContainsKey(text6))
					{
						PickerEntity pickerEntity3 = new PickerEntity();
						pickerEntity3.Key = text6;
						pickerEntity3.DisplayText = text6;
						pickerEntity3.IsResolved = false;
						hashtable.Add(pickerEntity3.Key, pickerEntity3);
						arrayList.Add(pickerEntity3);
					}
					else
					{
						hashtable.Add(text6, this.m_entityHash[text6]);
						arrayList.Add(this.m_entityHash[text6]);
					}
				}
			}
			if (dictionary.Count != hashtable.Count)
			{
				flag = true;
			}
			this.m_entityHashTemp = hashtable;
			this.m_listOrderTemp = arrayList;
			this.m_Validated = false;
			return flag;
		}

		// Token: 0x0600932B RID: 37675 RVA: 0x003F2FC8 File Offset: 0x003F11C8
		private static string GetAttribute(string key, string input)
		{
			int num = input.IndexOf(key + "=");
			if (num == -1)
			{
				return string.Empty;
			}
			string text = input.Substring(num + key.Length + 1, 1);
			int num2;
			if (text != "'" && text != "\"")
			{
				num += key.Length + 1;
				num2 = input.IndexOfAny(new char[] { ' ', '/' }, num);
			}
			else
			{
				num += key.Length + 2;
				num2 = input.IndexOf(text, num);
			}
			return input.Substring(num, num2 - num);
		}

		// Token: 0x0600932C RID: 37676 RVA: 0x003F306C File Offset: 0x003F126C
		private void RegisterEntityCallbackScript()
		{
			string text = string.Empty;
			if (this.Page.ClientScript.IsStartupScriptRegistered(base.GetType(), this.ClientID + "_setInitialData"))
			{
				text = "_" + SPUtility.GetNewIdPrefix(this.Context);
			}
			SPPageContentManager.RegisterStartupScript(this, base.GetType(), this.ClientID + text + "_setInitialData", string.Concat(new string[]
			{
				"var currentEntityEditorXml='",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.GenerateCallbackData(this.Entities, false)),
				"';\r\nvar currentEntityEditorContextId='",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"';\r\nEnsureScriptParams('entityeditor.js', 'EntityEditorCallback', currentEntityEditorXml, currentEntityEditorContextId, true);"
			}));
		}

		// Token: 0x0600932D RID: 37677 RVA: 0x003F3122 File Offset: 0x003F1322
		protected virtual string GenerateErrorScript(PickerEntity errorEntity, PickerEntity[] matches)
		{
			return string.Empty;
		}

		// Token: 0x0600932E RID: 37678 RVA: 0x003F312C File Offset: 0x003F132C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			this.TableLayout = new Table();
			this.TableLayout.ID = "OuterTable";
			this.TableLayout.CellPadding = 0;
			this.TableLayout.CellSpacing = 0;
			this.HiddenSpanData = new HtmlInputHidden();
			this.HiddenSpanData.ID = "hiddenSpanData";
			this.Controls.Add(this.HiddenSpanData);
			this.HiddenOriginalEntities = new HtmlInputHidden();
			this.HiddenOriginalEntities.ID = "OriginalEntities";
			this.Controls.Add(this.HiddenOriginalEntities);
			this.HiddenEntityKey = new HtmlInputHidden();
			this.HiddenEntityKey.ID = "HiddenEntityKey";
			this.Controls.Add(this.HiddenEntityKey);
			this.HiddenEntityDisplayText = new HtmlInputHidden();
			this.HiddenEntityDisplayText.ID = "HiddenEntityDisplayText";
			this.Controls.Add(this.HiddenEntityDisplayText);
			TableRow tableRow = new TableRow();
			this.TableLayout.Rows.Add(tableRow);
			TableCell tableCell = new TableCell();
			tableCell.Attributes.Add("valign", "top");
			tableRow.Cells.Add(tableCell);
			Table table = new Table();
			table.Style.Add("table-layout", "fixed");
			table.Attributes.Add("cellpadding", "0");
			table.Attributes.Add("cellspacing", "0");
			table.Width = Unit.Percentage(100.0);
			tableCell.Controls.Add(table);
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			tableCell2.ID = "containerCell";
			table.Rows.Add(tableRow2);
			tableRow2.Cells.Add(tableCell2);
			this.UpLevelDiv = new HtmlGenericControl("div");
			this.UpLevelDiv.ID = "upLevelDiv";
			this.UpLevelDiv.Attributes.Add("name", "upLevelDiv");
			this.UpLevelDiv.Attributes.Add("class", "ms-inputuserfield ms-inputBox");
			this.UpLevelDiv.Attributes.Add("tabindex", this.InternalTabIndex.ToString(CultureInfo.InvariantCulture));
			tableCell2.Controls.Add(this.UpLevelDiv);
			this.DownLevelTextBox = new TextBox();
			this.DownLevelTextBox.ID = "downlevelTextBox";
			this.DownLevelTextBox.CssClass = "ms-inputuserfield ms-inputBox";
			this.DownLevelTextBox.TextMode = TextBoxMode.MultiLine;
			this.DownLevelTextBox.Attributes.Add("style", "wordwrap: break-word;");
			this.DownLevelTextBox.TabIndex = this.InternalTabIndex;
			tableCell2.Controls.Add(this.DownLevelTextBox);
			tableRow = new TableRow();
			this.TableLayout.Rows.Add(tableRow);
			TableCell tableCell3 = new TableCell();
			this.ErrorPlaceHolder = new PlaceHolder();
			this.ErrorLabel = new Label();
			this.ErrorLabel.ID = "errorLabel";
			this.ErrorLabel.CssClass = "ms-error";
			this.ErrorPlaceHolder.Controls.Add(this.ErrorLabel);
			tableCell3.Controls.Add(this.ErrorPlaceHolder);
			tableRow.Cells.Add(tableCell3);
			this.Controls.Add(this.TableLayout);
		}

		// Token: 0x0600932F RID: 37679 RVA: 0x003F3496 File Offset: 0x003F1696
		public bool IsIE55Plus()
		{
			return EntityEditor.IsIE55Plus(this.Context);
		}

		// Token: 0x17002C30 RID: 11312
		// (get) Token: 0x06009330 RID: 37680 RVA: 0x003F34A4 File Offset: 0x003F16A4
		protected bool UseContentEditableControl
		{
			get
			{
				bool flag = false;
				if (this.Context != null && this.Context.Request != null && SPUtility.IsAccessibilityMode(this.Context.Request))
				{
					flag = true;
				}
				return this.IsIE55Plus() && !flag;
			}
		}

		// Token: 0x06009331 RID: 37681 RVA: 0x003F34EC File Offset: 0x003F16EC
		internal static bool IsIE55Plus(HttpContext context)
		{
			if (context != null)
			{
				if (context.Request == null)
				{
					return true;
				}
				HttpBrowserCapabilities browser = context.Request.Browser;
				if (browser == null)
				{
					return true;
				}
				if ((browser.Type.IndexOf("IE") >= 0 || browser.Type.IndexOf("InternetExplorer", StringComparison.OrdinalIgnoreCase) >= 0) && browser.Win32 && (browser.MajorVersion >= 6 || (browser.MajorVersion >= 5 && browser.MinorVersion >= 0.5)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06009332 RID: 37682 RVA: 0x003F356C File Offset: 0x003F176C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.ValidatorEnabled)
			{
				this.Page.Validators.Add(this);
			}
			base.Load += this.Page_Load;
		}

		// Token: 0x06009333 RID: 37683 RVA: 0x003F35A0 File Offset: 0x003F17A0
		private void Page_Load(object sender, EventArgs e)
		{
			if (!this.Page.IsPostBack)
			{
				this.IsChanged = false;
			}
		}

		// Token: 0x06009334 RID: 37684 RVA: 0x003F35B6 File Offset: 0x003F17B6
		private bool IsV4Plus()
		{
			return SPContext.Current.Web.UIVersion > 3;
		}

		// Token: 0x06009335 RID: 37685 RVA: 0x003F35CA File Offset: 0x003F17CA
		protected virtual void OnEntityDeserialized(PickerEntity pe)
		{
		}

		// Token: 0x06009336 RID: 37686 RVA: 0x003F35CC File Offset: 0x003F17CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.Page.RegisterRequiresPostBack(this);
			ScriptLink.Register(this, this.Page, "entityeditor.js", false);
			this.RegisterScriptsAndVariables();
			if (this.Page.IsPostBack && this.m_Validated)
			{
				if (this.UseContentEditableControl || this.PreferContentEditableDiv)
				{
					this.UpLevelDiv.InnerHtml = string.Empty;
				}
				else
				{
					this.DownLevelTextBox.Text = string.Empty;
				}
				if (!this.IsValid)
				{
					this.SetFocus();
				}
			}
			this.HiddenOriginalEntities.Value = PickerEntity.ConvertEntitiesToXmlData(this.Entities);
			if (!this.MultiSelect && this.Entities.Count > 0 && ((PickerEntity)this.Entities[0]).IsResolved)
			{
				PickerEntity pickerEntity = (PickerEntity)this.Entities[0];
				this.HiddenEntityKey.Value = pickerEntity.Key;
				this.HiddenEntityDisplayText.Value = pickerEntity.DisplayText;
			}
			this.DownLevelTextBox.Attributes.Add("onkeydown", string.Concat(new string[]
			{
				"return onKeyDownRw('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"', ",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.MaximumHeight.ToString(CultureInfo.InvariantCulture)),
				", ",
				this.AllowTypeIn.ToString().ToLower(CultureInfo.InvariantCulture),
				", event);"
			}));
			this.DownLevelTextBox.Attributes.Add("onkeyup", "return onKeyUpRw('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "');");
			this.DownLevelTextBox.Attributes.Add("title", this.Title);
			this.DownLevelTextBox.Width = Unit.Percentage(100.0);
			this.DownLevelTextBox.Rows = this.Rows;
			this.DownLevelTextBox.TabIndex = this.InternalTabIndex;
			string text = string.Concat(new string[]
			{
				"if(typeof(ExternalCustomControlCallback)=='function'){ if(ShouldCallCustomCallBack('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"',event)){if(!ValidatePickerControl('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"')){ShowValidationError();return false;}else {ExternalCustomControlCallback('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"');}}}"
			});
			this.DownLevelTextBox.Attributes.Add("onblur", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
			this.DownLevelTextBox.Attributes.Add("onfocus", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) }));
			this.DownLevelTextBox.Attributes.Add("onchange", "updateControlValue('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "');");
			string text2 = (SPUtility.IsCompatibilityLevel15Up ? "word-wrap: break-word;overflow-x: hidden;" : "word-wrap: break-word;overflow-x: hidden; background-color: window; color: windowtext;");
			if (this.MultiSelect)
			{
				text2 += "overflow-y: auto;";
			}
			this.UpLevelDiv.Attributes.Add("style", text2);
			this.UpLevelDiv.Attributes.Add("role", "textbox");
			this.UpLevelDiv.Attributes.Add("aria-haspopup", "true");
			this.UpLevelDiv.Attributes.Add("aria-multiline", "true");
			this.UpLevelDiv.Attributes.Add("onclick", "onClickRw(true, true,event,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "');");
			this.UpLevelDiv.Attributes.Add("onDragStart", "canEvt(event);");
			this.UpLevelDiv.Attributes.Add("onkeydown", string.Concat(new string[]
			{
				"return onKeyDownRw('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"', ",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.MaximumHeight.ToString(CultureInfo.InvariantCulture)),
				", ",
				this.AllowTypeIn.ToString().ToLower(CultureInfo.InvariantCulture),
				", event);"
			}));
			this.UpLevelDiv.Attributes.Add("onkeyup", "return onKeyUpRw('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "');");
			this.UpLevelDiv.Attributes.Add("onCopy", "docopy('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "',event);");
			this.UpLevelDiv.Attributes.Add("onPaste", "dopaste('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "',event);");
			this.UpLevelDiv.Attributes.Add("onchange", "updateControlValue('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "');");
			this.UpLevelDiv.Attributes.Add("title", this.Title);
			this.UpLevelDiv.Attributes.Add("rows", this.Rows.ToString(CultureInfo.InvariantCulture));
			this.UpLevelDiv.Attributes.Add("spellcheck", "false");
			if (this.PreferContentEditableDiv)
			{
				if (this.Enabled && (this.DialogControl == null || this.DialogControl.MultiSelect))
				{
					this.UpLevelDiv.Attributes.Add("contentEditable", "true");
				}
				else
				{
					this.UpLevelDiv.Attributes.Remove("contentEditable");
				}
				if (this.UseContentEditableControl)
				{
					this.UpLevelDiv.Attributes.Add("onfocusin", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) }));
					this.UpLevelDiv.Attributes.Add("onfocusout", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
					this.UpLevelDiv.Attributes.Add("tabindex", this.InternalTabIndex.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					this.UpLevelDiv.Attributes.Add("onblur", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
					this.UpLevelDiv.Attributes.Add("onfocus", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) }));
					this.UpLevelDiv.Attributes.Add("tabindex", "0");
				}
				this.DownLevelTextBox.Attributes.Add("style", "display: none;position: absolute; ");
			}
			else if (this.UseContentEditableControl)
			{
				if (this.Enabled && (this.DialogControl == null || this.DialogControl.MultiSelect))
				{
					this.UpLevelDiv.Attributes.Add("contentEditable", "true");
				}
				else
				{
					this.UpLevelDiv.Attributes.Remove("contentEditable");
				}
				this.UpLevelDiv.Attributes.Add("onfocusin", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[] { SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) }));
				this.UpLevelDiv.Attributes.Add("onfocusout", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
				this.UpLevelDiv.Attributes.Add("tabindex", this.InternalTabIndex.ToString(CultureInfo.InvariantCulture));
				this.DownLevelTextBox.Attributes.Add("style", "display: none;position: absolute; ");
			}
			else
			{
				this.UpLevelDiv.Attributes.Add("style", "display: none;position: absolute; ");
			}
			this.SetCustomAttributes();
			this.RegisterCustomScripts();
			this.TableLayout.Width = this.Width;
			this.TableLayout.CssClass = this.CssClass;
		}

		// Token: 0x06009337 RID: 37687 RVA: 0x003F3E08 File Offset: 0x003F2008
		private void RegisterScriptsAndVariables()
		{
			if ((this.Page.IsPostBack && this.m_Validated) || !this.Page.IsPostBack)
			{
				this.RegisterEntityCallbackScript();
			}
			SPPageContentManager.RegisterStartupScript(this, base.GetType(), this.ClientID + "_firstLoadResize", string.Concat(new string[]
			{
				"PickerAdjustHeight('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
				"', ",
				this.MaximumHeight.ToString(CultureInfo.InvariantCulture),
				");"
			}));
			SPPageContentManager.RegisterClientScriptBlock(this, base.GetType(), "errorMessage", "var EntityEditor_ItemTooLong = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ItemNameTooLong", new object[0])) + "';");
			SPPageContentManager.RegisterClientScriptBlock(this, base.GetType(), "searching", "var L_PleaseWait_TEXT = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("pickerDlgShowWait", new object[0])) + "';");
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(EntityEditor), "_PICKER_IS_IE5_PLUS_"))
			{
				SPPageContentManager.RegisterClientScriptBlock(this, typeof(EntityEditor), "_PICKER_IS_IE5_PLUS_", "var EntityEditor_UseContentEditableControl = " + (this.UseContentEditableControl ? "true;" : "false;"));
			}
			ScriptManager.RegisterOnSubmitStatement(this, typeof(EntityEditor), "__EDITOR_SUBMIT__" + this.ClientID, "copyUplevelToHidden('" + SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID) + "');");
		}

		// Token: 0x06009338 RID: 37688 RVA: 0x003F3F98 File Offset: 0x003F2198
		private void SetCustomAttributes()
		{
			base.Attributes.Add("preferContentEditableDiv", this.PreferContentEditableDiv ? "true" : "false");
			this.UpLevelDiv.Attributes.Add("preferContentEditableDiv", this.PreferContentEditableDiv ? "true" : "false");
			this.DownLevelTextBox.Attributes.Add("renderAsContentEditableDiv", this.PreferContentEditableDiv ? "true" : "false");
			base.Attributes.Add("allowTypeIn", this.AllowTypeIn ? "true" : "false");
			base.Attributes.Add("editorOldValue", "");
			base.Attributes.Add("inValidate", "false");
			base.Attributes.Add("value", (this.Entities.Count == 0) ? string.Empty : "true");
			if (this.AllowEmpty)
			{
				base.Attributes.Add("allowEmpty", "1");
			}
			base.Attributes.Add("ShowEntityDisplayTextInTextBox", this.ShowEntityDisplayTextInTextBox ? "1" : "0");
			base.Attributes.Add("EEAfterCallbackClientScript", this.AfterCallbackClientScript);
			base.Attributes.Add("showDataValidationErrorBorder", this.ShowDataValidationErrorBorder ? "true" : "false");
			this.DownLevelTextBox.AutoPostBack = this.autoPostBack;
			this.DownLevelTextBox.Attributes.Add("AutoPostBack", this.autoPostBack ? "1" : "0");
			this.UpLevelDiv.Attributes.Add("AutoPostBack", this.autoPostBack ? "1" : "0");
		}

		// Token: 0x06009339 RID: 37689 RVA: 0x003F4170 File Offset: 0x003F2370
		private void RegisterCustomScripts()
		{
			if (!string.IsNullOrEmpty(this.OnValueChangedClientScript))
			{
				this.DownLevelTextBox.Attributes.Add("onchange", this.OnValueChangedClientScript);
				this.DownLevelTextBox.Attributes.Add("onvaluesetfrompicker", this.OnValueChangedClientScript);
				this.UpLevelDiv.Attributes.Add("onchange", this.OnValueChangedClientScript);
				this.UpLevelDiv.Attributes.Add("onvaluesetfrompicker", this.OnValueChangedClientScript);
			}
		}

		// Token: 0x0600933A RID: 37690 RVA: 0x003F41F6 File Offset: 0x003F23F6
		internal string GenerateCallbackData(ArrayList entities, bool append)
		{
			return EntityEditor.GenerateCallbackData(entities, this.ErrorMessage, this.DoEncodeErrorMessage, this.EntitySeparator, this.MaximumHeight, append);
		}

		// Token: 0x0600933B RID: 37691 RVA: 0x003F4218 File Offset: 0x003F2418
		internal static string GenerateCallbackData(ArrayList entities, string errorMessage, bool doEncodeErrorMessage, char entitySeparator, int maximumHeight, bool append)
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			xmlTextWriter.WriteStartElement("Entities");
			xmlTextWriter.WriteAttributeString("Append", append.ToString());
			xmlTextWriter.WriteAttributeString("Error", errorMessage);
			xmlTextWriter.WriteAttributeString("DoEncodeErrorMessage", doEncodeErrorMessage.ToString());
			if (entitySeparator != '\0')
			{
				xmlTextWriter.WriteAttributeString("Separator", entitySeparator.ToString());
			}
			xmlTextWriter.WriteAttributeString("MaxHeight", maximumHeight.ToString(CultureInfo.InvariantCulture));
			foreach (object obj in entities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				xmlTextWriter.WriteRaw(pickerEntity.ToXmlData());
			}
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.Close();
			return stringBuilder.ToString();
		}

		// Token: 0x0600933C RID: 37692 RVA: 0x003F430C File Offset: 0x003F250C
		public void SetFocus()
		{
			string text = "<script type=\"text/javascript\">";
			if (this.UseContentEditableControl || this.PreferContentEditableDiv)
			{
				text = text + "var obj=document.getElementById(getSubControlID('" + this.ClientID + "', 'upLevelDiv'));";
			}
			else
			{
				text = text + "var obj=document.getElementById(getSubControlID('" + this.ClientID + "', 'downlevelTextBox'));";
			}
			text += "if (obj!=null) \r\n                         { \r\n                            try \r\n                            {\r\n                                obj.focus(); \r\n                            } \r\n                            catch(e) \r\n                            {\r\n                            } \r\n                        }</script>";
			ScriptManager.RegisterStartupScript(this, base.GetType(), "__SetEditorFocus__", text, false);
		}

		// Token: 0x0600933D RID: 37693 RVA: 0x003F437E File Offset: 0x003F257E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaiseCallbackEvent(string eventArgument)
		{
			this.inputArgument = eventArgument;
		}

		// Token: 0x0600933E RID: 37694 RVA: 0x003F4387 File Offset: 0x003F2587
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public string GetCallbackResult()
		{
			return this.InvokeCallbackEvent(this.inputArgument);
		}

		// Token: 0x0600933F RID: 37695 RVA: 0x003F4398 File Offset: 0x003F2598
		private string InvokeCallbackEvent(string eventArgument)
		{
			this.EnsureChildControls();
			string text = EntityEditor.StrEatUpNbsp(eventArgument);
			this.ParseSpanData(text);
			this.Validate();
			return this.GenerateCallbackData(this.Entities, false);
		}

		// Token: 0x040051B7 RID: 20919
		internal const string SkipCallbackScriptRegistration = "EntityEditor_SkipCallbackScriptRegistration";

		// Token: 0x040051B8 RID: 20920
		private const string m_DownLevelId = "downlevelTextBox";

		// Token: 0x040051B9 RID: 20921
		private const string m_ErrorLabelId = "errorLabel";

		// Token: 0x040051BA RID: 20922
		private const string m_UpLevelId = "upLevelDiv";

		// Token: 0x040051BB RID: 20923
		private const string m_HiddenId = "hiddenSpanData";

		// Token: 0x040051BC RID: 20924
		private const string HiddenEntityKeyId = "HiddenEntityKey";

		// Token: 0x040051BD RID: 20925
		private const string HiddenEntityDisplayTextId = "HiddenEntityDisplayText";

		// Token: 0x040051BE RID: 20926
		private const string OuterTableId = "OuterTable";

		// Token: 0x040051BF RID: 20927
		protected const string CheckNamesId = "checkNames";

		// Token: 0x040051C0 RID: 20928
		protected const string BrowseButtonId = "browse";

		// Token: 0x040051C1 RID: 20929
		private const string IsIE5PlusId = "_PICKER_IS_IE5_PLUS_";

		// Token: 0x040051C2 RID: 20930
		private const string m_UpStyle = "word-wrap: break-word;overflow-x: hidden;";

		// Token: 0x040051C3 RID: 20931
		private const string m_UpStyleOld = "word-wrap: break-word;overflow-x: hidden; background-color: window; color: windowtext;";

		// Token: 0x040051C4 RID: 20932
		private const string m_MultiSelectStyle = "overflow-y: auto;";

		// Token: 0x040051C5 RID: 20933
		protected const string innerCellId = "containerCell";

		// Token: 0x040051C6 RID: 20934
		private const string strTabIndex = "__TABINDEX__";

		// Token: 0x040051C7 RID: 20935
		private const string strIsChanged = "ISCHANGED";

		// Token: 0x040051C8 RID: 20936
		private const string strMaximumHeight = "MAXHEIGHT";

		// Token: 0x040051C9 RID: 20937
		private const string strRows = "ROWS";

		// Token: 0x040051CA RID: 20938
		private const string strMultiSelect = "MULTISELECT";

		// Token: 0x040051CB RID: 20939
		private const string strCustomProperty = "CUSTOMPROPERTY";

		// Token: 0x040051CC RID: 20940
		private const string strTitle = "TITLE";

		// Token: 0x040051CD RID: 20941
		private const string strEntitySeparator = "ENTITYSEPARATOR";

		// Token: 0x040051CE RID: 20942
		private const string strAllowTypeIn = "ALLOWTYPEIN";

		// Token: 0x040051CF RID: 20943
		private const string strAfterCallbackClientScript = "AFTERCALLBACKCLIENTSCRIPT";

		// Token: 0x040051D0 RID: 20944
		private const string strDoEncodeErrorMessage = "DOENCODEERRORMESSAGE";

		// Token: 0x040051D1 RID: 20945
		private const bool defaultDoEncodeErrorMessage = true;

		// Token: 0x040051D2 RID: 20946
		private const string strCannotBeBlankErrorMessage = "CANNOTBEBLANKERRORMESSAGE";

		// Token: 0x040051D3 RID: 20947
		private const string strIsValid = "ISVALID";

		// Token: 0x040051D4 RID: 20948
		private string inputArgument;

		// Token: 0x040051D5 RID: 20949
		protected Table TableLayout;

		// Token: 0x040051D6 RID: 20950
		protected Label ErrorLabel;

		// Token: 0x040051D7 RID: 20951
		protected PlaceHolder ErrorPlaceHolder;

		// Token: 0x040051D8 RID: 20952
		private bool showDataValidationErrorBorder;

		// Token: 0x040051D9 RID: 20953
		private bool preferContentEditableDiv;

		// Token: 0x040051DA RID: 20954
		private string m_strErrorMessage = string.Empty;

		// Token: 0x040051DB RID: 20955
		private bool m_Validated;

		// Token: 0x040051DC RID: 20956
		private Hashtable m_entityHash = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x040051DD RID: 20957
		private ArrayList m_listOrder = new ArrayList();

		// Token: 0x040051DE RID: 20958
		private Hashtable m_entityHashTemp = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

		// Token: 0x040051DF RID: 20959
		private ArrayList m_listOrderTemp = new ArrayList();

		// Token: 0x040051E0 RID: 20960
		private ArrayList m_listRevalidation = new ArrayList();

		// Token: 0x040051E1 RID: 20961
		private string onValueChangedClientScript = string.Empty;

		// Token: 0x040051E2 RID: 20962
		private TextBox m_DownLevelTextBox;

		// Token: 0x040051E3 RID: 20963
		private HtmlGenericControl m_UpLevelDiv;

		// Token: 0x040051E4 RID: 20964
		protected HtmlInputHidden HiddenSpanData;

		// Token: 0x040051E5 RID: 20965
		private HtmlInputHidden HiddenOriginalEntities;

		// Token: 0x040051E6 RID: 20966
		private HtmlInputHidden HiddenEntityKey;

		// Token: 0x040051E7 RID: 20967
		private HtmlInputHidden HiddenEntityDisplayText;

		// Token: 0x040051E8 RID: 20968
		private PickerDialog DialogControl;

		// Token: 0x040051E9 RID: 20969
		protected short InternalTabIndex;

		// Token: 0x040051EA RID: 20970
		private bool autoPostBack;

		// Token: 0x040051EB RID: 20971
		private static char[] ms_EntitySeparatorCharArray = new char[] { ';', '；', '﹔', '︔', '⍮', '⁏', '፤', '؛' };
	}
}
