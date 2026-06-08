using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002397 RID: 9111
	[PersistChildren(false)]
	[ParseChildren(ChildrenAsProperties = true)]
	[ProxyDesigner("Microsoft.Web.Design.Remote.FpDataSourceProxyDesigner, Microsoft.Web.Design.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPDataSource : DataSourceControl, ICloneable
	{
		// Token: 0x17006AB0 RID: 27312
		// (get) Token: 0x0601652F RID: 91439 RVA: 0x0088AEC4 File Offset: 0x008890C4
		// (set) Token: 0x06016530 RID: 91440 RVA: 0x0088AED1 File Offset: 0x008890D1
		[DefaultValue("SPDataSourceMode.List")]
		public SPDataSourceMode DataSourceMode
		{
			get
			{
				return this.GetView().DataSourceMode;
			}
			set
			{
				this.GetView().DataSourceMode = value;
			}
		}

		// Token: 0x17006AB1 RID: 27313
		// (get) Token: 0x06016531 RID: 91441 RVA: 0x0088AEDF File Offset: 0x008890DF
		// (set) Token: 0x06016532 RID: 91442 RVA: 0x0088AEEC File Offset: 0x008890EC
		internal bool DataViewRender
		{
			get
			{
				return this.GetView().DataViewRender;
			}
			set
			{
				this.GetView().DataViewRender = value;
			}
		}

		// Token: 0x17006AB2 RID: 27314
		// (get) Token: 0x06016533 RID: 91443 RVA: 0x0088AEFA File Offset: 0x008890FA
		// (set) Token: 0x06016534 RID: 91444 RVA: 0x0088AF07 File Offset: 0x00889107
		[DefaultValue("")]
		public string SelectCommand
		{
			get
			{
				return this.GetView().SelectCommand;
			}
			set
			{
				this.GetView().SelectCommand = value;
			}
		}

		// Token: 0x17006AB3 RID: 27315
		// (get) Token: 0x06016535 RID: 91445 RVA: 0x0088AF15 File Offset: 0x00889115
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this.GetView().SelectParameters;
			}
		}

		// Token: 0x17006AB4 RID: 27316
		// (get) Token: 0x06016536 RID: 91446 RVA: 0x0088AF22 File Offset: 0x00889122
		// (set) Token: 0x06016537 RID: 91447 RVA: 0x0088AF2F File Offset: 0x0088912F
		[DefaultValue("")]
		public string UpdateCommand
		{
			get
			{
				return this.GetView().UpdateCommand;
			}
			set
			{
				this.GetView().UpdateCommand = value;
			}
		}

		// Token: 0x17006AB5 RID: 27317
		// (get) Token: 0x06016538 RID: 91448 RVA: 0x0088AF3D File Offset: 0x0088913D
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public ParameterCollection UpdateParameters
		{
			get
			{
				return this.GetView().UpdateParameters;
			}
		}

		// Token: 0x17006AB6 RID: 27318
		// (get) Token: 0x06016539 RID: 91449 RVA: 0x0088AF4A File Offset: 0x0088914A
		// (set) Token: 0x0601653A RID: 91450 RVA: 0x0088AF57 File Offset: 0x00889157
		[DefaultValue("")]
		public string InsertCommand
		{
			get
			{
				return this.GetView().InsertCommand;
			}
			set
			{
				this.GetView().InsertCommand = value;
			}
		}

		// Token: 0x17006AB7 RID: 27319
		// (get) Token: 0x0601653B RID: 91451 RVA: 0x0088AF65 File Offset: 0x00889165
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public ParameterCollection InsertParameters
		{
			get
			{
				return this.GetView().InsertParameters;
			}
		}

		// Token: 0x17006AB8 RID: 27320
		// (get) Token: 0x0601653C RID: 91452 RVA: 0x0088AF72 File Offset: 0x00889172
		// (set) Token: 0x0601653D RID: 91453 RVA: 0x0088AF7F File Offset: 0x0088917F
		[DefaultValue("")]
		public string DeleteCommand
		{
			get
			{
				return this.GetView().DeleteCommand;
			}
			set
			{
				this.GetView().DeleteCommand = value;
			}
		}

		// Token: 0x17006AB9 RID: 27321
		// (get) Token: 0x0601653E RID: 91454 RVA: 0x0088AF8D File Offset: 0x0088918D
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection DeleteParameters
		{
			get
			{
				return this.GetView().DeleteParameters;
			}
		}

		// Token: 0x17006ABA RID: 27322
		// (get) Token: 0x0601653F RID: 91455 RVA: 0x0088AF9A File Offset: 0x0088919A
		// (set) Token: 0x06016540 RID: 91456 RVA: 0x0088AFA7 File Offset: 0x008891A7
		[DefaultValue(false)]
		public bool UseInternalName
		{
			get
			{
				return this.GetView().UseInternalName;
			}
			set
			{
				this.GetView().UseInternalName = value;
			}
		}

		// Token: 0x17006ABB RID: 27323
		// (get) Token: 0x06016541 RID: 91457 RVA: 0x0088AFB5 File Offset: 0x008891B5
		// (set) Token: 0x06016542 RID: 91458 RVA: 0x0088AFC2 File Offset: 0x008891C2
		[DefaultValue(false)]
		public bool UseServerDataFormat
		{
			get
			{
				return this.GetView().UseServerDataFormat;
			}
			set
			{
				this.GetView().UseServerDataFormat = value;
			}
		}

		// Token: 0x17006ABC RID: 27324
		// (get) Token: 0x06016543 RID: 91459 RVA: 0x0088AFD0 File Offset: 0x008891D0
		// (set) Token: 0x06016544 RID: 91460 RVA: 0x0088AFDD File Offset: 0x008891DD
		[DefaultValue(false)]
		public bool IncludeHidden
		{
			get
			{
				return this.GetView().IncludeHidden;
			}
			set
			{
				this.GetView().IncludeHidden = value;
			}
		}

		// Token: 0x17006ABD RID: 27325
		// (get) Token: 0x06016545 RID: 91461 RVA: 0x0088AFEB File Offset: 0x008891EB
		// (set) Token: 0x06016546 RID: 91462 RVA: 0x0088AFF8 File Offset: 0x008891F8
		[DefaultValue(false)]
		public bool IncludeRootFolder
		{
			get
			{
				return this.GetView().IncludeRootFolder;
			}
			set
			{
				this.GetView().IncludeRootFolder = value;
			}
		}

		// Token: 0x17006ABE RID: 27326
		// (get) Token: 0x06016547 RID: 91463 RVA: 0x0088B006 File Offset: 0x00889206
		// (set) Token: 0x06016548 RID: 91464 RVA: 0x0088B013 File Offset: 0x00889213
		[DefaultValue(false)]
		public bool RecurrenceRowset
		{
			get
			{
				return this.GetView().RecurrenceRowset;
			}
			set
			{
				this.GetView().RecurrenceRowset = value;
			}
		}

		// Token: 0x17006ABF RID: 27327
		// (get) Token: 0x06016549 RID: 91465 RVA: 0x0088B021 File Offset: 0x00889221
		// (set) Token: 0x0601654A RID: 91466 RVA: 0x0088B02E File Offset: 0x0088922E
		[DefaultValue(SPViewScope.Default)]
		public SPViewScope Scope
		{
			get
			{
				return this.GetView().Scope;
			}
			set
			{
				this.GetView().Scope = value;
			}
		}

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x0601654B RID: 91467 RVA: 0x0088B03C File Offset: 0x0088923C
		// (remove) Token: 0x0601654C RID: 91468 RVA: 0x0088B074 File Offset: 0x00889274
		public event EventHandler Selecting;

		// Token: 0x0601654D RID: 91469 RVA: 0x0088B0A9 File Offset: 0x008892A9
		public SPDataSource()
		{
		}

		// Token: 0x0601654E RID: 91470 RVA: 0x0088B0B4 File Offset: 0x008892B4
		public SPDataSource(SPList list)
		{
			this.List = list;
			this.UseInternalName = true;
			this.SelectCommand = "<View/>";
			DataFormParameter dataFormParameter = new DataFormParameter
			{
				Name = "ListID",
				ParameterKey = "ListID",
				PropertyName = "ParameterValues",
				DefaultValue = list.InternalName
			};
			this.SelectParameters.Add(dataFormParameter);
			this.InsertParameters.Add(dataFormParameter);
			this.UpdateParameters.Add(dataFormParameter);
			this.DeleteParameters.Add(dataFormParameter);
		}

		// Token: 0x0601654F RID: 91471 RVA: 0x0088B14C File Offset: 0x0088934C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override ICollection GetViewNames()
		{
			return new ArrayList(1) { SPDataSource.DefaultViewName };
		}

		// Token: 0x06016550 RID: 91472 RVA: 0x0088B16D File Offset: 0x0088936D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override DataSourceView GetView(string viewName)
		{
			if (viewName == null || (viewName.Length != 0 && viewName != SPDataSource.DefaultViewName))
			{
				throw new ArgumentException();
			}
			return this.GetView();
		}

		// Token: 0x06016551 RID: 91473 RVA: 0x0088B193 File Offset: 0x00889393
		public SPDataSourceView GetView()
		{
			if (this._view == null)
			{
				this._view = new SPDataSourceView(this, SPDataSource.DefaultViewName);
			}
			return this._view;
		}

		// Token: 0x17006AC0 RID: 27328
		// (get) Token: 0x06016552 RID: 91474 RVA: 0x0088B1B4 File Offset: 0x008893B4
		internal Guid ListGuid
		{
			get
			{
				return this.GetView().ListGuid;
			}
		}

		// Token: 0x17006AC1 RID: 27329
		// (get) Token: 0x06016553 RID: 91475 RVA: 0x0088B1C1 File Offset: 0x008893C1
		internal int ListItemID
		{
			get
			{
				return this.GetView().ListItemID;
			}
		}

		// Token: 0x06016554 RID: 91476 RVA: 0x0088B1CE File Offset: 0x008893CE
		internal void ResetListItemID()
		{
			this.GetView().ResetListItemID();
		}

		// Token: 0x17006AC2 RID: 27330
		// (set) Token: 0x06016555 RID: 91477 RVA: 0x0088B1DB File Offset: 0x008893DB
		internal SPContext ItemContext
		{
			set
			{
				this.GetView().ItemContext = value;
			}
		}

		// Token: 0x17006AC3 RID: 27331
		// (get) Token: 0x06016556 RID: 91478 RVA: 0x0088B1E9 File Offset: 0x008893E9
		internal SPListItem ListItem
		{
			get
			{
				return this.GetView().ListItem;
			}
		}

		// Token: 0x17006AC4 RID: 27332
		// (get) Token: 0x06016557 RID: 91479 RVA: 0x0088B1F6 File Offset: 0x008893F6
		internal int ListItemCount
		{
			get
			{
				return this.GetView().ListItemCount;
			}
		}

		// Token: 0x06016558 RID: 91480 RVA: 0x0088B203 File Offset: 0x00889403
		internal static bool IsSystemPropertyName(string propertyName)
		{
			return propertyName != null && propertyName.StartsWith(SPDataSource.SystemPropertyPrefix);
		}

		// Token: 0x17006AC5 RID: 27333
		// (get) Token: 0x06016559 RID: 91481 RVA: 0x0088B215 File Offset: 0x00889415
		internal string WebURL
		{
			get
			{
				return this.GetView().WebURL;
			}
		}

		// Token: 0x17006AC6 RID: 27334
		// (get) Token: 0x0601655A RID: 91482 RVA: 0x0088B222 File Offset: 0x00889422
		internal SPWeb Web
		{
			get
			{
				return this.GetView().Web;
			}
		}

		// Token: 0x0601655B RID: 91483 RVA: 0x0088B22F File Offset: 0x0088942F
		public SPList GetList()
		{
			return this.GetView().List;
		}

		// Token: 0x17006AC7 RID: 27335
		// (get) Token: 0x0601655C RID: 91484 RVA: 0x0088B23C File Offset: 0x0088943C
		// (set) Token: 0x0601655D RID: 91485 RVA: 0x0088B267 File Offset: 0x00889467
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public SPList List
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), base.GetType().Assembly, "List"))
				{
					return null;
				}
				return this.GetView().List;
			}
			set
			{
				this.GetView().List = value;
			}
		}

		// Token: 0x0601655E RID: 91486 RVA: 0x0088B275 File Offset: 0x00889475
		public virtual void OnSelecting(EventArgs arguments)
		{
			if (this.Selecting != null)
			{
				this.Selecting(this, arguments);
			}
		}

		// Token: 0x0601655F RID: 91487 RVA: 0x0088B28C File Offset: 0x0088948C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public object Clone()
		{
			SPDataSource spdataSource = new SPDataSource();
			spdataSource.DataSourceMode = this.DataSourceMode;
			spdataSource.UseInternalName = this.UseInternalName;
			spdataSource.UseServerDataFormat = this.UseServerDataFormat;
			spdataSource.IncludeHidden = this.IncludeHidden;
			spdataSource.Scope = this.Scope;
			spdataSource.SelectCommand = this.SelectCommand;
			spdataSource.UpdateCommand = this.UpdateCommand;
			spdataSource.InsertCommand = this.InsertCommand;
			spdataSource.DeleteCommand = this.DeleteCommand;
			foreach (object obj in this.SelectParameters)
			{
				Parameter parameter = (Parameter)obj;
				spdataSource.SelectParameters.Add(parameter);
			}
			foreach (object obj2 in this.UpdateParameters)
			{
				Parameter parameter2 = (Parameter)obj2;
				spdataSource.UpdateParameters.Add(parameter2);
			}
			foreach (object obj3 in this.InsertParameters)
			{
				Parameter parameter3 = (Parameter)obj3;
				spdataSource.InsertParameters.Add(parameter3);
			}
			foreach (object obj4 in this.DeleteParameters)
			{
				Parameter parameter4 = (Parameter)obj4;
				spdataSource.DeleteParameters.Add(parameter4);
			}
			return spdataSource;
		}

		// Token: 0x0400E415 RID: 58389
		private SPDataSourceView _view;

		// Token: 0x0400E416 RID: 58390
		public static readonly string DefaultViewName = "DefaultView";

		// Token: 0x0400E417 RID: 58391
		public static readonly string SystemPropertyPrefix = "__sp";
	}
}
