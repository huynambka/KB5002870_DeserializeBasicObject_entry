using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x0200171C RID: 5916
	[Obsolete("Use SPLimitedWebPartManager instead.")]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPWebPartCollection : CollectionBase, IList, ICollection, IEnumerable
	{
		// Token: 0x0600F4A6 RID: 62630 RVA: 0x005FB490 File Offset: 0x005F9690
		internal SPWebPartCollection(SPWebPartCollectionInitialState initialState)
		{
			this.m_web = initialState.Web;
			this.m_serverRelativeUrl = initialState.ServerRelativeUrl;
			this.m_pageView = initialState.PageView;
			this.m_initialized = false;
			this.m_hiddenInitialized = false;
			this.m_hiddenWebParts = null;
			this.m_includeHidden = initialState.IncludeHidden;
			this.m_forRender = initialState.ForRender;
			this.m_personalizationCount = 0;
			this.m_webPartManager = initialState.WebPartManager;
			if (this.m_webPartManager != null)
			{
				this.m_webPartManager.ThrowIfManagerIsInvalid();
			}
			this.LoadWebParts(initialState.IncludeHidden, initialState.IncludeHidden);
		}

		// Token: 0x17004B6C RID: 19308
		// (get) Token: 0x0600F4A7 RID: 62631 RVA: 0x005FB52C File Offset: 0x005F972C
		internal ArrayList NotIncludedWebParts
		{
			get
			{
				if (this.m_hiddenWebParts == null)
				{
					this.LoadWebParts(this.m_includeHidden, true);
					if (this.m_hiddenWebParts == null)
					{
						this.m_hiddenWebParts = new ArrayList();
					}
				}
				return this.m_hiddenWebParts;
			}
		}

		// Token: 0x17004B6D RID: 19309
		// (get) Token: 0x0600F4A8 RID: 62632 RVA: 0x005FB55C File Offset: 0x005F975C
		internal ArrayList AsArrayList
		{
			get
			{
				return base.InnerList;
			}
		}

		// Token: 0x17004B6E RID: 19310
		// (get) Token: 0x0600F4A9 RID: 62633 RVA: 0x005FB564 File Offset: 0x005F9764
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
		}

		// Token: 0x17004B6F RID: 19311
		// (get) Token: 0x0600F4AA RID: 62634 RVA: 0x005FB56C File Offset: 0x005F976C
		public string ServerRelativeUrl
		{
			get
			{
				return this.m_serverRelativeUrl;
			}
		}

		// Token: 0x17004B70 RID: 19312
		// (get) Token: 0x0600F4AB RID: 62635 RVA: 0x005FB574 File Offset: 0x005F9774
		public Storage Storage
		{
			get
			{
				if (this.m_pageView != PageView.Shared)
				{
					return Storage.Personal;
				}
				return Storage.Shared;
			}
		}

		// Token: 0x17004B71 RID: 19313
		public Microsoft.SharePoint.WebPartPages.WebPart this[int index]
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return (Microsoft.SharePoint.WebPartPages.WebPart)base.List[index];
			}
		}

		// Token: 0x17004B72 RID: 19314
		public Microsoft.SharePoint.WebPartPages.WebPart this[Guid storageKey]
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				foreach (object obj in base.List)
				{
					Microsoft.SharePoint.WebPartPages.WebPart webPart = (Microsoft.SharePoint.WebPartPages.WebPart)obj;
					if (WSSProps.GetStorageKey(webPart, this.WebPartManager.AttachedProperties).Equals(storageKey))
					{
						return webPart;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x17004B73 RID: 19315
		// (get) Token: 0x0600F4AE RID: 62638 RVA: 0x005FB610 File Offset: 0x005F9810
		public object SyncRoot
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this;
			}
		}

		// Token: 0x17004B74 RID: 19316
		// (get) Token: 0x0600F4AF RID: 62639 RVA: 0x005FB613 File Offset: 0x005F9813
		public bool IsSynchronized
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17004B75 RID: 19317
		// (get) Token: 0x0600F4B0 RID: 62640 RVA: 0x005FB616 File Offset: 0x005F9816
		internal bool IsPersonalized
		{
			get
			{
				return this.m_personalizationCount > 0;
			}
		}

		// Token: 0x17004B76 RID: 19318
		// (get) Token: 0x0600F4B2 RID: 62642 RVA: 0x005FB62A File Offset: 0x005F982A
		// (set) Token: 0x0600F4B1 RID: 62641 RVA: 0x005FB621 File Offset: 0x005F9821
		internal int PersonalizationCount
		{
			get
			{
				return this.m_personalizationCount;
			}
			set
			{
				this.m_personalizationCount = value;
			}
		}

		// Token: 0x17004B77 RID: 19319
		// (get) Token: 0x0600F4B3 RID: 62643 RVA: 0x005FB632 File Offset: 0x005F9832
		internal SPUserStorageCollection LengthByUser
		{
			get
			{
				return this.WebPartManager.LengthByUser;
			}
		}

		// Token: 0x17004B78 RID: 19320
		// (get) Token: 0x0600F4B4 RID: 62644 RVA: 0x005FB63F File Offset: 0x005F983F
		// (set) Token: 0x0600F4B5 RID: 62645 RVA: 0x005FB660 File Offset: 0x005F9860
		internal SPWebPartManager WebPartManager
		{
			get
			{
				if (this.m_webPartManager == null)
				{
					throw new InvalidOperationException();
				}
				this.m_webPartManager.ThrowIfManagerIsInvalid();
				return this.m_webPartManager;
			}
			set
			{
				if (this.m_webPartManager == null)
				{
					this.m_webPartManager = value;
					if (this.m_webPartManager != null)
					{
						this.m_webPartManager.ThrowIfManagerIsInvalid();
					}
				}
			}
		}

		// Token: 0x0600F4B6 RID: 62646 RVA: 0x005FB684 File Offset: 0x005F9884
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(Microsoft.SharePoint.WebPartPages.WebPart[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException();
			}
			for (int i = 0; i < base.Count; i++)
			{
				array.SetValue(this[i], index + i);
			}
		}

		// Token: 0x0600F4B7 RID: 62647 RVA: 0x005FB6BC File Offset: 0x005F98BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public Guid Add(Microsoft.SharePoint.WebPartPages.WebPart webPart)
		{
			SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart);
			return this.WebPartManager.AddWebPartInternal(spsupersetWebPart);
		}

		// Token: 0x0600F4B8 RID: 62648 RVA: 0x005FB6DC File Offset: 0x005F98DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public Guid Add(global::System.Web.UI.WebControls.WebParts.WebPart webPart, bool throwIfLocked)
		{
			SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(webPart);
			return this.WebPartManager.AddWebPartInternal(spsupersetWebPart, throwIfLocked);
		}

		// Token: 0x0600F4B9 RID: 62649 RVA: 0x005FB700 File Offset: 0x005F9900
		internal void OnWebPartAdding(WebPartEventArgs eventArgs)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = eventArgs.WebPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart == null)
			{
				return;
			}
			if (webPart.Web == null || webPart.Web != this.m_web)
			{
				webPart.Web = this.m_web;
			}
		}

		// Token: 0x0600F4BA RID: 62650 RVA: 0x005FB740 File Offset: 0x005F9940
		internal void OnWebPartAdded(WebPartEventArgs eventArgs)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = eventArgs.WebPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart == null)
			{
				return;
			}
			if (!webPart.IsClosed || this.m_includeHidden)
			{
				base.InnerList.Add(webPart);
			}
			else if (this.m_hiddenWebParts != null)
			{
				this.m_hiddenWebParts.Add(webPart);
			}
			if (Storage.Personal == this.Storage)
			{
				this.m_personalizationCount++;
			}
			webPart.ParentCollection = this;
		}

		// Token: 0x0600F4BB RID: 62651 RVA: 0x005FB7B0 File Offset: 0x005F99B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public Guid Add(string dwp)
		{
			if (dwp == null)
			{
				throw new ArgumentNullException();
			}
			global::System.Web.UI.WebControls.WebParts.WebPart webPart;
			using (StringReader stringReader = new StringReader(dwp))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				string text;
				webPart = this.WebPartManager.ImportWebPart(xmlTextReader, out text);
				if (webPart == null)
				{
					throw new WebPartPageUserException(text);
				}
			}
			SPSupersetWebPart spsupersetWebPart;
			if (this.WebPartManager.ImportedZoneId == null)
			{
				spsupersetWebPart = new SPSupersetWebPart(webPart);
			}
			else
			{
				spsupersetWebPart = new SPSupersetWebPart(webPart, this.WebPartManager.ImportedZoneId, 0);
			}
			return this.WebPartManager.AddWebPartInternal(spsupersetWebPart);
		}

		// Token: 0x0600F4BC RID: 62652 RVA: 0x005FB84C File Offset: 0x005F9A4C
		internal void AddStatic(global::System.Web.UI.WebControls.WebParts.WebPart part)
		{
			if (part == null)
			{
				throw new ArgumentNullException();
			}
			if (part.Zone != null)
			{
				throw new InvalidOperationException();
			}
			base.InnerList.Add(part);
		}

		// Token: 0x0600F4BD RID: 62653 RVA: 0x005FB874 File Offset: 0x005F9A74
		public void Delete(Guid storageKey)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = (Microsoft.SharePoint.WebPartPages.WebPart)this.WebPartManager.ThrowIfInvalidStorageKey(storageKey, SPBehaviorInternal.Version2);
			this.WebPartManager.DeleteWebPartInternal(webPart);
		}

		// Token: 0x0600F4BE RID: 62654 RVA: 0x005FB8A0 File Offset: 0x005F9AA0
		internal void OnWebPartDeleting(WebPartCancelEventArgs cancelEventArgs)
		{
		}

		// Token: 0x0600F4BF RID: 62655 RVA: 0x005FB8A4 File Offset: 0x005F9AA4
		internal void OnWebPartDeleted(WebPartEventArgs eventArgs)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = eventArgs.WebPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart == null)
			{
				return;
			}
			base.InnerList.Remove(webPart);
			WebPartType spwebPartType = SPWebPartManager.GetSPWebPartType(webPart);
			if (WebPartType.Shared != spwebPartType)
			{
				this.m_personalizationCount--;
			}
			WSSProps.SetParentCollection(webPart, null);
		}

		// Token: 0x0600F4C0 RID: 62656 RVA: 0x005FB8ED File Offset: 0x005F9AED
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IList.Insert(int index, object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4C1 RID: 62657 RVA: 0x005FB8F4 File Offset: 0x005F9AF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IList.Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4C2 RID: 62658 RVA: 0x005FB8FB File Offset: 0x005F9AFB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new void Clear()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4C3 RID: 62659 RVA: 0x005FB902 File Offset: 0x005F9B02
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new IEnumerator GetEnumerator()
		{
			return base.GetEnumerator();
		}

		// Token: 0x0600F4C4 RID: 62660 RVA: 0x005FB90A File Offset: 0x005F9B0A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public int IndexOf(Microsoft.SharePoint.WebPartPages.WebPart webPart)
		{
			return base.List.IndexOf(webPart);
		}

		// Token: 0x0600F4C5 RID: 62661 RVA: 0x005FB918 File Offset: 0x005F9B18
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Contains(Microsoft.SharePoint.WebPartPages.WebPart webPart)
		{
			return base.List.Contains(webPart) || (!this.m_includeHidden && this.NotIncludedWebParts.Contains(webPart));
		}

		// Token: 0x0600F4C6 RID: 62662 RVA: 0x005FB944 File Offset: 0x005F9B44
		internal bool Contains(global::System.Web.UI.WebControls.WebParts.WebPart aspPart)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = aspPart as Microsoft.SharePoint.WebPartPages.WebPart;
			return webPart != null && this.Contains(webPart);
		}

		// Token: 0x0600F4C7 RID: 62663 RVA: 0x005FB964 File Offset: 0x005F9B64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IList.Remove(object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4C8 RID: 62664 RVA: 0x005FB96B File Offset: 0x005F9B6B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IList.RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4C9 RID: 62665 RVA: 0x005FB972 File Offset: 0x005F9B72
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public new void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4CA RID: 62666 RVA: 0x005FB979 File Offset: 0x005F9B79
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		int IList.Add(object value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600F4CB RID: 62667 RVA: 0x005FB980 File Offset: 0x005F9B80
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public Guid Add(ListViewWebPart listWebPart)
		{
			SPSupersetWebPart spsupersetWebPart = new SPSupersetWebPart(listWebPart);
			return this.WebPartManager.AddWebPartInternal(spsupersetWebPart);
		}

		// Token: 0x0600F4CC RID: 62668 RVA: 0x005FB9A0 File Offset: 0x005F9BA0
		internal void ApplyViewToListWebPart(string storageKey, string listID, string viewID, uint toolbarType, out uint flags, out uint baseViewId)
		{
			flags = 0U;
			try
			{
				this.m_web.Request.ApplyViewToListWebPart(this.m_web.Url, storageKey, listID, viewID, toolbarType, out flags, out baseViewId);
			}
			catch (Exception ex)
			{
				throw new WebPartPageUserException(ex.Message);
			}
		}

		// Token: 0x0600F4CD RID: 62669 RVA: 0x005FB9F4 File Offset: 0x005F9BF4
		internal void LoadWebParts(bool includeHidden, bool initializeHidden, bool initialized)
		{
			this.m_initialized = initialized;
			this.LoadWebParts(includeHidden, initializeHidden);
		}

		// Token: 0x0600F4CE RID: 62670 RVA: 0x005FBA08 File Offset: 0x005F9C08
		private void LoadWebParts(bool includeHidden, bool initializeHidden)
		{
			ArrayList innerList = base.InnerList;
			if (this.m_initialized && this.m_hiddenInitialized)
			{
				if (this.m_includeHidden != includeHidden)
				{
					this.m_includeHidden = includeHidden;
					if (includeHidden)
					{
						if (this.m_hiddenWebParts == null)
						{
							return;
						}
						using (IEnumerator enumerator = this.m_hiddenWebParts.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								Control control = (Control)obj;
								base.InnerList.Add(control);
							}
							return;
						}
					}
					if (this.m_hiddenWebParts != null)
					{
						foreach (object obj2 in this.m_hiddenWebParts)
						{
							Control control2 = (Control)obj2;
							base.InnerList.Remove(control2);
						}
					}
				}
				return;
			}
			if (HttpContext.Current != null)
			{
				IEnumerable closedWebParts = this.WebPartManager.ClosedWebParts;
			}
			IEnumerable enumerable;
			if (HttpContext.Current != null && this.WebPartManager.OnPage)
			{
				IEnumerable webParts = this.WebPartManager.WebParts;
				enumerable = webParts;
			}
			else
			{
				enumerable = this.WebPartManager.LimitedWebPartManager.WebParts;
			}
			IEnumerable enumerable2 = enumerable;
			foreach (object obj3 in enumerable2)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj3;
				Microsoft.SharePoint.WebPartPages.WebPart webPart2 = webPart as Microsoft.SharePoint.WebPartPages.WebPart;
				if (webPart2 != null)
				{
					bool flag = !webPart.IsClosed;
					webPart2.ParentCollection = this;
					if (this.WebPartManager.GetIsPersonalized(webPart))
					{
						this.m_personalizationCount++;
					}
					if ((!this.m_initialized || !flag) && !this.m_hiddenInitialized && (flag || includeHidden || initializeHidden))
					{
						if (flag || includeHidden)
						{
							innerList.Add(webPart);
						}
						if (!flag)
						{
							if (this.m_hiddenWebParts == null)
							{
								this.m_hiddenWebParts = new ArrayList(5);
							}
							this.m_hiddenWebParts.Add(webPart);
						}
					}
				}
			}
			if (this.IsPersonalized)
			{
				this.m_pageView = PageView.Personal;
			}
			this.m_initialized = true;
			if (initializeHidden)
			{
				this.m_hiddenInitialized = true;
			}
		}

		// Token: 0x0600F4CF RID: 62671 RVA: 0x005FBC54 File Offset: 0x005F9E54
		internal void UpdateNotIncludedCollection(global::System.Web.UI.WebControls.WebParts.WebPart part)
		{
			ArrayList notIncludedWebParts = this.NotIncludedWebParts;
			if (!part.IsClosed)
			{
				if (!this.m_includeHidden)
				{
					base.InnerList.Insert(0, part);
				}
			}
			else if (!this.m_includeHidden)
			{
				base.InnerList.Remove(part);
			}
			if (!part.IsClosed)
			{
				notIncludedWebParts.Remove(part);
				return;
			}
			notIncludedWebParts.Add(part);
		}

		// Token: 0x0600F4D0 RID: 62672 RVA: 0x005FBCB3 File Offset: 0x005F9EB3
		public void CacheInvalidate(Guid storageKey, Storage storage)
		{
			this.WebPartManager.CacheWriteInternal(storageKey, null, storage, true);
		}

		// Token: 0x0600F4D1 RID: 62673 RVA: 0x005FBCC4 File Offset: 0x005F9EC4
		public void SaveChanges(Guid storageKey)
		{
			this.WebPartManager.SaveChanges(storageKey);
		}

		// Token: 0x0600F4D2 RID: 62674 RVA: 0x005FBCD2 File Offset: 0x005F9ED2
		public void DeletePersonalizations(Guid storageKey)
		{
			this.WebPartManager.ResetPersonalizationState(storageKey);
		}

		// Token: 0x0600F4D3 RID: 62675 RVA: 0x005FBCE0 File Offset: 0x005F9EE0
		public void DeleteAllPersonalizations()
		{
			this.WebPartManager.ResetAllPersonalizationState();
		}

		// Token: 0x0600F4D4 RID: 62676 RVA: 0x005FBCED File Offset: 0x005F9EED
		public void DeleteAllPersonalizations(int userId)
		{
			this.WebPartManager.ResetAllPersonalizationState(userId);
		}

		// Token: 0x0600F4D5 RID: 62677 RVA: 0x005FBCFC File Offset: 0x005F9EFC
		internal void RevertToShared()
		{
			this.m_personalizationCount = 0;
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart = (global::System.Web.UI.WebControls.WebParts.WebPart)obj;
				if (WebPartType.Personalized == SPWebPartManager.GetSPWebPartType(webPart))
				{
					this.WebPartManager.SetSPWebPartType(webPart, WebPartType.Shared);
				}
				else if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(webPart))
				{
					arrayList.Add(webPart);
				}
			}
			foreach (object obj2 in arrayList)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart2 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj2;
				base.InnerList.Remove(webPart2);
				WSSProps.SetParentCollection(webPart2, null);
			}
			arrayList.Clear();
			foreach (object obj3 in this.NotIncludedWebParts)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart3 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj3;
				if (WebPartType.Personalized == SPWebPartManager.GetSPWebPartType(webPart3))
				{
					this.WebPartManager.SetSPWebPartType(webPart3, WebPartType.Shared);
				}
				else if (WebPartType.OnlyForMe == SPWebPartManager.GetSPWebPartType(webPart3))
				{
					arrayList.Add(webPart3);
				}
			}
			foreach (object obj4 in arrayList)
			{
				global::System.Web.UI.WebControls.WebParts.WebPart webPart4 = (global::System.Web.UI.WebControls.WebParts.WebPart)obj4;
				this.NotIncludedWebParts.Remove(webPart4);
				WSSProps.SetParentCollection(webPart4, null);
			}
		}

		// Token: 0x0600F4D6 RID: 62678 RVA: 0x005FBEAC File Offset: 0x005FA0AC
		internal void BasicRemove(global::System.Web.UI.WebControls.WebParts.WebPart aspPart)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = aspPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart != null)
			{
				base.InnerList.Remove(webPart);
			}
		}

		// Token: 0x0600F4D7 RID: 62679 RVA: 0x005FBED0 File Offset: 0x005FA0D0
		internal void BasicAdd(global::System.Web.UI.WebControls.WebParts.WebPart aspPart)
		{
			Microsoft.SharePoint.WebPartPages.WebPart webPart = aspPart as Microsoft.SharePoint.WebPartPages.WebPart;
			if (webPart != null)
			{
				base.InnerList.Add(webPart);
			}
		}

		// Token: 0x040097F0 RID: 38896
		private SPWeb m_web;

		// Token: 0x040097F1 RID: 38897
		private string m_serverRelativeUrl;

		// Token: 0x040097F2 RID: 38898
		private PageView m_pageView;

		// Token: 0x040097F3 RID: 38899
		private bool m_initialized;

		// Token: 0x040097F4 RID: 38900
		private bool m_hiddenInitialized;

		// Token: 0x040097F5 RID: 38901
		private ArrayList m_hiddenWebParts;

		// Token: 0x040097F6 RID: 38902
		private bool m_includeHidden;

		// Token: 0x040097F7 RID: 38903
		private int m_personalizationCount;

		// Token: 0x040097F8 RID: 38904
		private SPWebPartManager m_webPartManager;

		// Token: 0x040097F9 RID: 38905
		private bool m_forRender;
	}
}
