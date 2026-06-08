using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Forms;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[ComVisible(false)]
public sealed class ElementDesigner : IntrinsicElementDesigner, IWebElementDesigner, IControlDesignerTag, IControlDesignerView, IControlDesignerBehavior, IWebSmartTasksProvider
{
	private class SkinAutoFormat : DesignerAutoFormat
	{
		public SkinAutoFormat(string skinName)
			: base(skinName)
		{
		}

		public override void Apply(System.Web.UI.Control Control)
		{
		}
	}

	private class ApplyAutoFormatContext
	{
		internal string autoFormat;

		internal bool isSkin;
	}

	private class NestedContainerParent : System.Web.UI.Control, INamingContainer
	{
	}

	private const string CONTROL_USERDATA_KEY = "MWD_WebElementDesigner";

	private static Font _dialogFont = null;

	private ViewRendering _viewRendering;

	private ViewEventHandler _viewEventHandler;

	private ViewFlags _viewFlags;

	private bool _fControlIsDirty;

	private bool _fReadWriteDesigner;

	private int _blockViewUpdatesCount;

	private SmartTasks _smartTasks;

	private TemplateEditingUI _templateEditingUI;

	private bool _fUserControlLoadComplete;

	private IDictionary _stateDictionary;

	private HybridDictionary _nestedContainers;

	private HybridDictionary _nestedContainerParents;

	private bool _gettingAutoFormatPreview;

	private bool _useDesignTimeHtmlProvider;

	private bool _inSetEditableRegionContent;

	private static Type _iDesignTimeHtmlProviderType = null;

	private static MethodInfo _getDesignTimeHtmlMethod = null;

	private static readonly string DefaultSkinName = SR.GetString(SR.Ids.BDLAFDefaultSkin);

	private static readonly Regex EvalRegex = new Regex("\\G\\s*<%\\s*\\$\\s*(?<expressionPrefix>.*):(?<code>.*)?%>\\s*\\z", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.ExplicitCapture | RegexOptions.Singleline | RegexOptions.CultureInvariant);

	private static readonly string PlaceHolderDesignTimeHtmlTemplate = "<table cellpadding=4 cellspacing=0 style=\"font:messagebox;color:buttontext;background-color:buttonface;border: solid 1px;border-top-color:buttonhighlight;border-left-color:buttonhighlight;border-bottom-color:buttonshadow;border-right-color:buttonshadow\">\r\n              <tr><td nowrap><span style=\"font-weight:bold\">{0}</span> - {1}</td></tr>\r\n              <tr><td>{2}</td></tr>\r\n            </table>";

	internal static readonly string ErrorDesignTimeHtmlTemplate = "<table cellpadding=\"4\" cellspacing=\"0\" style=\"font: messagebox; color: buttontext; background-color: buttonface; border: solid 1px; border-top-color: buttonhighlight; border-left-color: buttonhighlight; border-bottom-color: buttonshadow; border-right-color: buttonshadow\">\r\n                <tr><td nowrap><span style=\"font-weight: bold; color: red\">{0}</span> - {1}</td></tr>\r\n                <tr><td>{2}</td></tr>\r\n              </table>";

	internal new HtmlControlDesigner Designer => base.Designer;

	internal IDictionary StateDictionary
	{
		get
		{
			if (_stateDictionary == null)
			{
				_stateDictionary = new DesignerStateDictionary(base.Element);
			}
			return _stateDictionary;
		}
	}

	internal Unit DefaultWidthForTemplateView
	{
		get
		{
			if (!(base.Control is WebControl))
			{
				return new Unit(0);
			}
			return ((WebControl)base.Control).Width;
		}
	}

	internal bool DesignTimeHtmlRequiresLoadComplete
	{
		get
		{
			if (Designer is ControlDesigner { DesignTimeHtmlRequiresLoadComplete: not false })
			{
				return true;
			}
			if ((_viewFlags & ViewFlags.DesignTimeHtmlRequiresLoadComplete) != 0)
			{
				return true;
			}
			if (_fReadWriteDesigner)
			{
				return true;
			}
			return false;
		}
	}

	public bool InTemplateMode
	{
		get
		{
			if (_templateEditingUI != null)
			{
				return _templateEditingUI.InTemplateMode;
			}
			return false;
		}
	}

	internal bool BlockViewUpdates
	{
		get
		{
			return _blockViewUpdatesCount > 0;
		}
		set
		{
			if (value)
			{
				_blockViewUpdatesCount++;
			}
			else
			{
				_blockViewUpdatesCount--;
			}
		}
	}

	private Type IDesignTimeHtmlProviderType
	{
		get
		{
			if (_iDesignTimeHtmlProviderType == null)
			{
				AssemblyName assemblyName = new AssemblyName(Assembly.GetExecutingAssembly().FullName);
				assemblyName.Name = "Microsoft.SharePoint";
				Assembly assembly = Assembly.Load(assemblyName);
				if (assembly != null)
				{
					_iDesignTimeHtmlProviderType = assembly.GetType("Microsoft.SharePoint.WebControls.IDesignTimeHtmlProvider");
				}
			}
			return _iDesignTimeHtmlProviderType;
		}
	}

	private MethodInfo GetDesignTimeHtmlMethod
	{
		get
		{
			if (_getDesignTimeHtmlMethod == null)
			{
				_getDesignTimeHtmlMethod = IDesignTimeHtmlProviderType.GetMethod("GetDesignTimeHtml");
			}
			return _getDesignTimeHtmlMethod;
		}
	}

	internal bool UseDesignTimeHtmlProvider
	{
		get
		{
			return _useDesignTimeHtmlProvider;
		}
		set
		{
			_useDesignTimeHtmlProvider = value;
		}
	}

	internal bool InSetEditableRegionContent => _inSetEditableRegionContent;

	bool IControlDesignerTag.IsDirty
	{
		get
		{
			RejectCrossThreadCall();
			return _fControlIsDirty;
		}
	}

	DesignerRegion IControlDesignerView.ContainingRegion
	{
		get
		{
			RejectCrossThreadCall();
			int indexRegion;
			IWebElementDesigner parentDesigner = base.Element.GetParentDesigner(out indexRegion);
			if (parentDesigner != null)
			{
				ElementDesigner elementDesigner = parentDesigner as ElementDesigner;
				if (indexRegion != -1)
				{
					return elementDesigner.GetRegionFromIndex(indexRegion);
				}
			}
			return null;
		}
	}

	IDesigner IControlDesignerView.NamingContainerDesigner
	{
		get
		{
			RejectCrossThreadCall();
			int indexRegion;
			IWebElementDesigner parentDesigner = base.Element.GetParentDesigner(out indexRegion);
			while (parentDesigner != null)
			{
				ElementDesigner elementDesigner = parentDesigner as ElementDesigner;
				if (elementDesigner.Control is INamingContainer)
				{
					return elementDesigner.Designer;
				}
				parentDesigner = elementDesigner.Element.GetParentDesigner(out indexRegion);
			}
			return null;
		}
	}

	bool IControlDesignerView.SupportsRegions
	{
		get
		{
			RejectCrossThreadCall();
			return true;
		}
	}

	object IControlDesignerBehavior.DesignTimeElementView => null;

	string IControlDesignerBehavior.DesignTimeHtml
	{
		get
		{
			return null;
		}
		set
		{
			if (value != null)
			{
				UpdateView();
			}
		}
	}

	event ViewEventHandler IControlDesignerView.ViewEvent
	{
		add
		{
			RejectCrossThreadCall();
			_viewEventHandler = (ViewEventHandler)Delegate.Combine(_viewEventHandler, value);
		}
		remove
		{
			RejectCrossThreadCall();
			_viewEventHandler = (ViewEventHandler)Delegate.Remove(_viewEventHandler, value);
		}
	}

	internal ElementDesigner(DocumentDesigner webDocumentDesigner, IWebElement webElement, System.Web.UI.Control control)
		: base(webDocumentDesigner, webElement, control)
	{
		InitializeDialogFont(base.DesignerHost);
		if (base.Control != null && base.Control != null)
		{
			IDictionary userData = ((IControlDesignerAccessor)control).UserData;
			if (userData != null)
			{
				userData["MWD_WebElementDesigner"] = this;
			}
		}
	}

	private static void InitializeDialogFont(IDesignerHost designerHost)
	{
		if (_dialogFont == null)
		{
			_dialogFont = SystemFonts.MessageBoxFont;
		}
	}

	bool IWebSmartTasksProvider.ActionPanelCannotBeClosed()
	{
		if (_smartTasks != null)
		{
			return _smartTasks.UnableToClose;
		}
		return false;
	}

	bool IWebSmartTasksProvider.IsInTemplateMode()
	{
		return InTemplateMode;
	}

	void IWebSmartTasksProvider.OnBeginSmartTasksAction()
	{
		((IWebSmartTasksSite)base.Element).OnBeginSmartTasksAction();
	}

	void IWebSmartTasksProvider.OnCloseSmartTasks(object sender, EventArgs e)
	{
		_smartTasks = null;
		((IWebSmartTasksSite)base.Element).OnCloseSmartTasks();
	}

	void IWebSmartTasksProvider.OnEndSmartTasksAction()
	{
		((IWebSmartTasksSite)base.Element).OnEndSmartTasksAction();
	}

	void IWebSmartTasksProvider.Destroy()
	{
		Destroy();
	}

	bool IWebSmartTasksProvider.TranslateAcceleratorAsACmd(ref MSG msg)
	{
		return ((IWebSmartTasksSite)base.Element).TranslateAcceleratorAsACmd(ref msg);
	}

	DesignerActionListCollection IWebSmartTasksProvider.GetDesignerActionLists()
	{
		DesignerActionListCollection designerActionListCollection = null;
		if (Designer != null)
		{
			DesignerActionService designerActionService = (DesignerActionService)base.DesignerHost.GetService(typeof(DesignerActionService));
			if (designerActionService != null)
			{
				designerActionListCollection = designerActionService.GetComponentActions(Designer.Component);
			}
			if (Designer is ControlDesigner controlDesigner && controlDesigner.AutoFormats.Count > 0)
			{
				if (designerActionListCollection == null)
				{
					designerActionListCollection = new DesignerActionListCollection();
				}
				designerActionListCollection.Insert(0, new AutoFormatActionList(this));
			}
		}
		if (base.Control != null && base.Control is Content && !base.DocumentDesigner.Document.GetContentIsDefault((base.Control as Content).ContentPlaceHolderID))
		{
			if (designerActionListCollection == null)
			{
				designerActionListCollection = new DesignerActionListCollection();
			}
			designerActionListCollection.Add(new ZoomActionList(this));
		}
		if (_templateEditingUI != null)
		{
			if (designerActionListCollection == null)
			{
				designerActionListCollection = new DesignerActionListCollection();
			}
			else if (_templateEditingUI.InTemplateMode)
			{
				designerActionListCollection.Clear();
			}
			designerActionListCollection.Add(new TemplateEditingActionList(_templateEditingUI, base.Element));
		}
		IWebDataFormElementCallback dataFormElementCallback = base.Element.GetDataFormElementCallback();
		if (dataFormElementCallback != null)
		{
			if (designerActionListCollection == null)
			{
				designerActionListCollection = new DesignerActionListCollection();
			}
			DataFormElementActionList dataFormElementActionList = new DataFormElementActionList(this, base.Control, dataFormElementCallback);
			designerActionListCollection.Add(dataFormElementActionList);
			DataFormElementActionList.ModifyActionListsForListControl(designerActionListCollection, dataFormElementActionList);
		}
		return designerActionListCollection;
	}

	string IWebSmartTasksProvider.GetControlTypeName()
	{
		return base.ControlType.Name;
	}

	IServiceProvider IWebSmartTasksProvider.GetServiceProvider()
	{
		return base.DesignerHost;
	}

	Font IWebSmartTasksProvider.GetPanelFont()
	{
		if (_smartTasks == null)
		{
			return null;
		}
		return _smartTasks.PanelFont;
	}

	internal bool RegionIsNamingContainer(DesignerRegion region)
	{
		if (region is TemplatedEditableDesignerRegion templatedEditableDesignerRegion)
		{
			return !templatedEditableDesignerRegion.IsSingleInstanceTemplate;
		}
		return false;
	}

	public static ElementDesigner GetElementDesigner(System.Web.UI.Control control)
	{
		return (ElementDesigner)((IControlDesignerAccessor)control).UserData["MWD_WebElementDesigner"];
	}

	internal static IWebElement GetElement(System.Web.UI.Control control)
	{
		return GetElementDesigner(control)?.Element;
	}

	internal override void Initialize()
	{
		base.Initialize();
		if (Designer == null)
		{
			ArgumentException ex = new ArgumentException(string.Concat("Expected a designer of type HtmlControlDesigner but got the type ", Designer.GetType(), " for the control"), "this");
			throw ex;
		}
		if (GetTemplateGroupCount() > 0)
		{
			_templateEditingUI = new TemplateEditingUI(this, _dialogFont);
		}
		if (Designer is ControlDesigner { ReadOnly: false } controlDesigner && !(controlDesigner is ContainerControlDesigner))
		{
			ParseChildrenAttribute parseChildrenAttribute = null;
			Type type = Designer.Component.GetType();
			if (type != null)
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(ParseChildrenAttribute), inherit: true);
				if (customAttributes != null && customAttributes.Length == 1)
				{
					parseChildrenAttribute = (ParseChildrenAttribute)customAttributes[0];
					if (parseChildrenAttribute != null && !parseChildrenAttribute.ChildrenAsProperties)
					{
						_fReadWriteDesigner = true;
					}
				}
			}
		}
		DetermineUseDesignTimeHtmlProvider();
		UpdateView();
	}

	private void FireClickHandler(DesignerRegion rgn, Point pt)
	{
		if (_viewEventHandler != null)
		{
			ViewEventArgs e = new ViewEventArgs(ViewEvent.Click, rgn, new DesignerRegionMouseEventArgs(rgn, pt));
			_viewEventHandler(this, e);
		}
	}

	private void FirePaintHandler(Graphics graphics, Rectangle clipRect)
	{
		if (_viewEventHandler != null)
		{
			ViewEventArgs e = new ViewEventArgs(ViewEvent.Paint, null, new PaintEventArgs(graphics, clipRect));
			_viewEventHandler(this, e);
		}
	}

	internal void FireTemplateModeChangedHandler(TemplateGroup newTemplateGroup)
	{
		if (_viewEventHandler != null)
		{
			ViewEventArgs e = new ViewEventArgs(ViewEvent.TemplateModeChanged, null, new TemplateModeChangedEventArgs(newTemplateGroup));
			_viewEventHandler(this, e);
		}
	}

	private int GetIndexFromRegion(DesignerRegion region)
	{
		return _viewRendering.Regions.IndexOf(region);
	}

	internal DesignerRegion GetRegionFromIndex(int indexRegion)
	{
		if (_viewRendering.Regions.Count > 0)
		{
			return _viewRendering.Regions[indexRegion];
		}
		return null;
	}

	private EditableDesignerRegion GetEditableRegionFromIndex(int indexRegion)
	{
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		return regionFromIndex as EditableDesignerRegion;
	}

	internal INestedContainer GetNestedContainerForRegion(int indexRegion)
	{
		INestedContainer nestedContainer = null;
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		if (RegionIsNamingContainer(regionFromIndex))
		{
			string text = ((!(regionFromIndex is TemplateEditingUI.TemplateRegion)) ? ((TemplatedEditableDesignerRegion)regionFromIndex).Name : ((TemplateEditingUI.TemplateRegion)regionFromIndex).ContainerName);
			if (!string.IsNullOrEmpty(text))
			{
				if (_nestedContainers == null)
				{
					_nestedContainers = new HybridDictionary();
				}
				else
				{
					nestedContainer = _nestedContainers[text] as INestedContainer;
				}
				if (nestedContainer == null)
				{
					nestedContainer = base.TheDesignSurface.CreateNestedContainer(base.Control, text);
					if (nestedContainer != null)
					{
						_nestedContainers[text] = nestedContainer;
					}
				}
			}
		}
		return nestedContainer;
	}

	internal bool OwnsThisContainer(IContainer container)
	{
		if (_nestedContainers != null && _nestedContainers.Values != null)
		{
			IEnumerator enumerator = _nestedContainers.Values.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == container)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal void GetAllNestedComponents(ArrayList arrayList)
	{
		if (_nestedContainers == null || _nestedContainers.Values == null)
		{
			return;
		}
		IEnumerator enumerator = _nestedContainers.Values.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (!(enumerator.Current is IContainer { Components: var components }))
			{
				continue;
			}
			arrayList.AddRange(components);
			foreach (System.Web.UI.Control item in components)
			{
				GetElementDesigner(item)?.GetAllNestedComponents(arrayList);
			}
		}
	}

	internal System.Web.UI.Control GetParentForNestedContainer(IContainer container)
	{
		System.Web.UI.Control control = null;
		if (container != null)
		{
			if (_nestedContainerParents == null)
			{
				_nestedContainerParents = new HybridDictionary();
			}
			else
			{
				control = _nestedContainerParents[container] as System.Web.UI.Control;
			}
			if (control == null)
			{
				control = new NestedContainerParent();
				_nestedContainerParents[container] = control;
				System.Web.UI.Control control2 = base.DesignerHost.RootComponent as System.Web.UI.Control;
				control2.Controls.Add(control);
			}
		}
		return control;
	}

	private int GetTemplateGroupCount()
	{
		if ((_viewFlags & ViewFlags.TemplateEditing) == 0)
		{
			return 0;
		}
		if (!(Designer is ControlDesigner controlDesigner))
		{
			return 0;
		}
		if (controlDesigner.TemplateGroups == null)
		{
			return 0;
		}
		return controlDesigner.TemplateGroups.Count;
	}

	internal void UpdateTemplateEditingUI()
	{
		if (_templateEditingUI == null)
		{
			if (GetTemplateGroupCount() > 0)
			{
				_templateEditingUI = new TemplateEditingUI(this, _dialogFont);
			}
		}
		else if (GetTemplateGroupCount() == 0)
		{
			_templateEditingUI = null;
		}
	}

	internal void InitializeState(int designTimeAttributeCount, string[] designTimeAttributeNames, object[] designTimeAttributeValues)
	{
		for (int i = 0; i < designTimeAttributeCount; i++)
		{
			((IWebElementDesigner)this).SetDesignTimeAttribute(designTimeAttributeNames[i], designTimeAttributeValues[i]);
		}
	}

	private static FontSize Int2FontSize(int nFontSize)
	{
		return nFontSize switch
		{
			1 => FontSize.XXSmall, 
			2 => FontSize.XSmall, 
			3 => FontSize.Small, 
			4 => FontSize.Medium, 
			5 => FontSize.Large, 
			6 => FontSize.XLarge, 
			7 => FontSize.XXLarge, 
			_ => FontSize.NotSet, 
		};
	}

	private void RefreshSmartTasks()
	{
		try
		{
			if (_smartTasks != null && _smartTasks.Visible)
			{
				_smartTasks.RefreshMe();
			}
		}
		catch (Exception)
		{
		}
	}

	private void RejectCrossThreadCall()
	{
		if (Thread.CurrentThread != base.DocumentDesigner.PrimaryThread)
		{
			InvalidOperationException ex = new InvalidOperationException("Called from non-primary thread");
			throw ex;
		}
	}

	private void SetFontProperty(string fontProperty, object fontValue)
	{
		if (!(base.Control is WebControl webControl))
		{
			return;
		}
		PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(webControl)["Font"];
		if (propertyDescriptor != null)
		{
			PropertyDescriptor propertyDescriptor2 = TypeDescriptor.GetProperties(propertyDescriptor.PropertyType)[fontProperty];
			if (propertyDescriptor2 != null)
			{
				TriggerComponentChangeEvent(webControl, propertyDescriptor, beforeChange: true);
				propertyDescriptor2.SetValue(webControl.Font, fontValue);
				TriggerComponentChangeEvent(webControl, propertyDescriptor, beforeChange: false);
			}
		}
	}

	private void DetermineUseDesignTimeHtmlProvider()
	{
		if (base.DocumentDesigner.AllowUseDesignTimeHtmlProvider && base.Control != null && IDesignTimeHtmlProviderType.IsAssignableFrom(base.Control.GetType()))
		{
			Type type = base.Control.GetType();
			while (type != typeof(object))
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(DesignerAttribute), inherit: false);
				if (customAttributes != null && customAttributes.Length > 0)
				{
					break;
				}
				type = type.BaseType;
			}
			if (type != null && IDesignTimeHtmlProviderType.IsAssignableFrom(type))
			{
				UseDesignTimeHtmlProvider = false;
			}
			else
			{
				UseDesignTimeHtmlProvider = true;
			}
		}
		else
		{
			_useDesignTimeHtmlProvider = false;
		}
	}

	private string CreatePlaceHolderDesignTimeHtml(string instruction)
	{
		string name = base.Control.GetType().Name;
		string name2 = base.Control.Site.Name;
		if (instruction == null)
		{
			instruction = string.Empty;
		}
		return string.Format(CultureInfo.InvariantCulture, PlaceHolderDesignTimeHtmlTemplate, new object[3] { name, name2, instruction });
	}

	private string CreateErrorDesignTimeHtml(Exception e)
	{
		string name = base.Control.Site.Name;
		string text = string.Empty;
		if (e != null)
		{
			text = SPHttpUtility.HtmlEncode(e.Message);
		}
		return string.Format(CultureInfo.InvariantCulture, ErrorDesignTimeHtmlTemplate, new object[3]
		{
			SR.GetString(SR.Ids.DesignTimeHtmlError, CultureInfo.CurrentCulture),
			SPHttpUtility.HtmlEncode(name),
			text
		});
	}

	internal void UpdateView()
	{
		UpdateView(fSaveRegions: true);
	}

	internal void UpdateView(bool fSaveRegions)
	{
		if (BlockViewUpdates)
		{
			return;
		}
		RejectCrossThreadCall();
		if (Designer == null || (base.DocumentDesigner.IsLoading && DesignTimeHtmlRequiresLoadComplete))
		{
			return;
		}
		BlockViewUpdates = true;
		try
		{
			ControlDesigner controlDesigner = Designer as ControlDesigner;
			base.Element.SaveAllRegions();
			if (controlDesigner == null)
			{
				string content = CreatePlaceHolderDesignTimeHtml(null);
				_viewRendering = new ViewRendering(content, new DesignerRegionCollection());
			}
			else if (InTemplateMode)
			{
				_viewRendering = _templateEditingUI.GetViewRendering();
			}
			else if (!_fUserControlLoadComplete && Designer is UserControlDesigner)
			{
				if (_viewRendering == null)
				{
					string content2 = CreatePlaceHolderDesignTimeHtml(SR.GetString(SR.Ids.UserControlLoading, CultureInfo.CurrentCulture));
					_viewRendering = new ViewRendering(content2, new DesignerRegionCollection());
				}
			}
			else if (_fReadWriteDesigner)
			{
				string content3 = "<span style='width:100%;height:100%' " + DesignerRegion.DesignerRegionAttributeName + "='0'></span>";
				DesignerRegionCollection designerRegionCollection = new DesignerRegionCollection();
				EditableDesignerRegion editableDesignerRegion = new EditableDesignerRegion(controlDesigner, "Content");
				editableDesignerRegion.Description = SR.GetString(SR.Ids.DefaultReadWriteDesignerDescription, CultureInfo.CurrentUICulture);
				editableDesignerRegion.Properties[typeof(System.Web.UI.Control)] = (System.Web.UI.Control)controlDesigner.Component;
				designerRegionCollection.Add(editableDesignerRegion);
				_viewRendering = new ViewRendering(content3, designerRegionCollection);
			}
			else if (UseDesignTimeHtmlProvider)
			{
				string content4;
				try
				{
					content4 = (string)GetDesignTimeHtmlMethod.Invoke(base.Control, new object[0]);
				}
				catch (Exception e)
				{
					content4 = CreateErrorDesignTimeHtml(e);
				}
				_viewRendering = new ViewRendering(content4, new DesignerRegionCollection());
			}
			else
			{
				_viewRendering = controlDesigner.GetViewRendering();
			}
			if (_viewRendering != null)
			{
				base.Element.UpdateDesignTimeHtml(_viewRendering.Content, _viewRendering.Regions.Count);
				RefreshSmartTasks();
			}
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			BlockViewUpdates = false;
		}
	}

	protected override void Destroy()
	{
		((IWebSmartTasksProvider)this).CloseActionPanel();
		_stateDictionary = null;
		_nestedContainers = null;
		_nestedContainerParents = null;
		_templateEditingUI = null;
		base.Destroy();
		_viewRendering = null;
		_viewEventHandler = null;
		_viewFlags = (ViewFlags)0;
		_fControlIsDirty = false;
	}

	private DesignerAutoFormat AutoFormatFromName(string name, bool isSkin)
	{
		if (isSkin)
		{
			return new SkinAutoFormat(name);
		}
		if (Designer is ControlDesigner { AutoFormats: var autoFormats })
		{
			foreach (DesignerAutoFormat item in (IEnumerable)autoFormats)
			{
				if (item.Name == name)
				{
					return item;
				}
			}
		}
		return null;
	}

	private bool ApplyAutoFormatCallback(object context)
	{
		if (!(context is ApplyAutoFormatContext applyAutoFormatContext))
		{
			return false;
		}
		if (applyAutoFormatContext.isSkin)
		{
			if (applyAutoFormatContext.autoFormat.Equals(DefaultSkinName))
			{
				base.Control.SkinID = string.Empty;
			}
			else
			{
				base.Control.SkinID = applyAutoFormatContext.autoFormat;
			}
		}
		else if (Designer is ControlDesigner controlDesigner)
		{
			DesignerAutoFormat designerAutoFormat = AutoFormatFromName(applyAutoFormatContext.autoFormat, isSkin: false);
			if (designerAutoFormat != null)
			{
				designerAutoFormat.Apply(base.Control);
				controlDesigner.OnAutoFormatApplied(designerAutoFormat);
			}
		}
		return true;
	}

	void IWebElementDesigner.ApplyAutoFormat(string autoFormat, bool isSkin)
	{
		ApplyAutoFormatContext applyAutoFormatContext = new ApplyAutoFormatContext();
		applyAutoFormatContext.autoFormat = autoFormat;
		applyAutoFormatContext.isSkin = isSkin;
		ControlDesigner.InvokeTransactedChange(base.Control, ApplyAutoFormatCallback, applyAutoFormatContext, string.Format(CultureInfo.InvariantCulture, SR.GetString(SR.Ids.BDLAFAutoFormatTransactionDescription, CultureInfo.CurrentUICulture), new object[1] { base.Control.Site.Name }));
	}

	string IWebElementDesigner.GetAutoFormatPreviewHtml(string autoFormat, bool isSkin)
	{
		string text = string.Empty;
		if (!(Designer is ControlDesigner controlDesigner))
		{
			return string.Empty;
		}
		try
		{
			_gettingAutoFormatPreview = true;
			DesignerAutoFormat designerAutoFormat = AutoFormatFromName(autoFormat, isSkin);
			if (designerAutoFormat != null)
			{
				string skinID = string.Empty;
				if (isSkin)
				{
					skinID = base.Control.SkinID;
					if (autoFormat.Equals(DefaultSkinName))
					{
						base.Control.SkinID = string.Empty;
					}
					else
					{
						base.Control.SkinID = autoFormat;
					}
				}
				System.Web.UI.Control previewControl = designerAutoFormat.GetPreviewControl(base.Control);
				designerAutoFormat.Apply(previewControl);
				((IControlDesignerAccessor)previewControl).SetOwnerControl(base.Control);
				controlDesigner.ViewControl = previewControl;
				text = controlDesigner.GetDesignTimeHtml();
				if (isSkin)
				{
					IThemeResolutionService themeResolutionService = (IThemeResolutionService)Designer.Component.Site.GetService(typeof(IThemeResolutionService));
					if (themeResolutionService != null)
					{
						ThemeProvider stylesheetThemeProvider = themeResolutionService.GetStylesheetThemeProvider();
						if (stylesheetThemeProvider != null)
						{
							foreach (string cssFile in stylesheetThemeProvider.CssFiles)
							{
								text += string.Format(CultureInfo.InvariantCulture, "<link rel=\"stylesheet\" type=\"text/css\" href=\"{{0}}\" />", new object[1] { cssFile });
							}
						}
					}
				}
				if (isSkin)
				{
					base.Control.SkinID = skinID;
				}
				controlDesigner.ViewControlCreated = false;
			}
			else
			{
				if (controlDesigner != null && controlDesigner.ViewControl != base.Control)
				{
					IDesignerHost designerHost = (IDesignerHost)base.Control.Site.GetService(typeof(IDesignerHost));
					if (designerHost != null)
					{
						string outerHtml = base.Element.GetOuterHtml();
						controlDesigner.ViewControl = ControlParser.ParseControl(designerHost, outerHtml);
					}
				}
				text = controlDesigner.GetDesignTimeHtml();
				controlDesigner.ViewControlCreated = false;
			}
		}
		finally
		{
			_gettingAutoFormatPreview = false;
		}
		return text;
	}

	string[] IWebElementDesigner.GetAvailableSkins()
	{
		IThemeResolutionService themeResolutionService = (IThemeResolutionService)base.Control.Site.GetService(typeof(IThemeResolutionService));
		if (themeResolutionService != null)
		{
			ThemeProvider stylesheetThemeProvider = themeResolutionService.GetStylesheetThemeProvider();
			if (stylesheetThemeProvider != null)
			{
				ICollection skinsForControl = stylesheetThemeProvider.GetSkinsForControl(base.Control.GetType());
				string[] array = new string[skinsForControl.Count];
				int num = 0;
				{
					foreach (object item in skinsForControl)
					{
						if (string.IsNullOrEmpty((string)item))
						{
							array[num++] = DefaultSkinName;
						}
						else
						{
							array[num++] = (string)item;
						}
					}
					return array;
				}
			}
		}
		return new string[0];
	}

	string[] IWebElementDesigner.GetAvailableAutoFormats()
	{
		string[] array = null;
		if (Designer is ControlDesigner { AutoFormats: var autoFormats })
		{
			array = new string[autoFormats.Count];
			int num = 0;
			foreach (DesignerAutoFormat item in (IEnumerable)autoFormats)
			{
				array[num++] = item.Name;
			}
		}
		return array;
	}

	ControlContentType IWebElementDesigner.GetContentType()
	{
		object[] customAttributes = base.Control.GetType().GetCustomAttributes(typeof(ParseChildrenAttribute), inherit: true);
		if (customAttributes != null && customAttributes.Length == 1 && customAttributes[0] is ParseChildrenAttribute)
		{
			if (!((ParseChildrenAttribute)customAttributes[0]).ChildrenAsProperties)
			{
				return ControlContentType.Children;
			}
			return ControlContentType.InnerProperties;
		}
		return ControlContentType.None;
	}

	object IWebElementDesigner.GetControl()
	{
		return base.Control;
	}

	DataBindingCollection IWebElementDesigner.GetDataBindings()
	{
		return Designer.DataBindings;
	}

	ExpressionBindingCollection IWebElementDesigner.GetExpressionBindings()
	{
		return Designer.Expressions;
	}

	bool IWebElementDesigner.SupportsStyle()
	{
		return base.Control is WebControl;
	}

	void IWebElementDesigner.OnMove()
	{
		System.Web.UI.Control parent = base.Control.Parent;
		OnMove();
		if (parent != base.Control.Parent)
		{
			UpdateView();
		}
	}

	void IWebElementDesigner.OnSave()
	{
		if (Designer is ControlDesigner controlDesigner)
		{
			string text = ((!_fReadWriteDesigner) ? controlDesigner.GetPersistenceContent() : GetEditableRegionFromIndex(0).Content);
			if (text != null)
			{
				base.Element.SetInnerHtml(text);
			}
		}
	}

	void IWebElementDesigner.OnUserControlLoadComplete()
	{
		_fUserControlLoadComplete = true;
		UpdateView();
	}

	void IWebElementDesigner.EditTemplateGroup(int indexTemplateGroup)
	{
		if (_templateEditingUI != null)
		{
			_templateEditingUI.SwitchTemplate(indexTemplateGroup, -1, selectMe: true);
		}
	}

	int IWebElementDesigner.GetCurrentTemplateGroupIndex()
	{
		if (_templateEditingUI != null)
		{
			return _templateEditingUI.TemplateGroupIndex;
		}
		return -1;
	}

	string[] IWebElementDesigner.GetTemplateGroupNames()
	{
		if (_templateEditingUI != null)
		{
			return _templateEditingUI.TemplateGroupNames;
		}
		return new string[0];
	}

	string IWebElementDesigner.GetRegionName(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		return regionFromIndex.Name;
	}

	string IWebElementDesigner.GetRegionDescription(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		return regionFromIndex.Description;
	}

	bool IWebElementDesigner.ShouldHighlightRegion(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		return regionFromIndex.Highlight;
	}

	ControlCategories IWebElementDesigner.GetControlCategories()
	{
		ControlCategories controlCategories = ControlCategories.None;
		if (base.Control is IDataSource)
		{
			controlCategories |= ControlCategories.DataSource;
		}
		if (base.Control is IHierarchicalDataSource)
		{
			controlCategories |= ControlCategories.HierarchicalDataSource;
		}
		if (base.Control is WebPart)
		{
			controlCategories |= ControlCategories.WebPart;
		}
		if (!(Designer is ControlDesigner))
		{
			controlCategories |= ControlCategories.HtmlControlDesigner;
		}
		if (base.DocumentDesigner.IsRemoteAuthoringEnabled)
		{
			IRemoteAuthoringService theRemoteAuthoringService = base.DocumentDesigner.TheRemoteAuthoringService;
			if (theRemoteAuthoringService != null)
			{
				controlCategories |= theRemoteAuthoringService.GetProxyControlCategories(base.Control);
			}
		}
		return controlCategories;
	}

	bool IWebElementDesigner.IsContainerControl()
	{
		return Designer is ContainerControlDesigner;
	}

	bool IWebElementDesigner.IsContentDirty()
	{
		if (!(Designer is ControlDesigner controlDesigner))
		{
			return false;
		}
		return controlDesigner.IsDirty;
	}

	bool IWebElementDesigner.IsNonVisualControl()
	{
		return TypeDescriptor.GetAttributes(base.Control).Contains(NonVisualControlAttribute.NonVisual);
	}

	bool IWebElementDesigner.IsRegionEditable(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		return regionFromIndex is EditableDesignerRegion;
	}

	void IWebElementDesigner.RefreshDataSourceSchema()
	{
		if (Designer is IDataSourceDesigner dataSourceDesigner)
		{
			dataSourceDesigner.RefreshSchema(preferSilent: false);
		}
	}

	bool IWebElementDesigner.RegionNeedsHighlight(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		DesignerRegion regionFromIndex = GetRegionFromIndex(indexRegion);
		return regionFromIndex.Highlight;
	}

	bool IWebElementDesigner.RegionIsNamingContainer(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		return RegionIsNamingContainer(GetRegionFromIndex(indexRegion));
	}

	bool IWebElementDesigner.TemplateIsNamingContainer(string templateName)
	{
		if (Designer is ControlDesigner controlDesigner)
		{
			foreach (TemplateGroup item in (IEnumerable)controlDesigner.TemplateGroups)
			{
				TemplateDefinition[] templates = item.Templates;
				foreach (TemplateDefinition templateDefinition in templates)
				{
					if (templateName.Equals(templateDefinition.TemplatePropertyName, StringComparison.InvariantCultureIgnoreCase))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	string IWebElementDesigner.GetEditableRegionContent(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		EditableDesignerRegion editableRegionFromIndex = GetEditableRegionFromIndex(indexRegion);
		return editableRegionFromIndex.Content;
	}

	void IWebElementDesigner.SetEditableRegionContent(int indexRegion, string content)
	{
		try
		{
			_inSetEditableRegionContent = true;
			Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
			EditableDesignerRegion editableRegionFromIndex = GetEditableRegionFromIndex(indexRegion);
			editableRegionFromIndex.Content = content;
			_fControlIsDirty = true;
		}
		finally
		{
			_inSetEditableRegionContent = false;
		}
	}

	string IWebElementDesigner.GetEditableRegionWatermarkText(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		EditableDesignerRegion editableRegionFromIndex = GetEditableRegionFromIndex(indexRegion);
		return editableRegionFromIndex.Description;
	}

	bool IWebElementDesigner.EditableRegionSupportsServerControlsOnly(int indexRegion)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, 0, _viewRendering.Regions.Count);
		EditableDesignerRegion editableRegionFromIndex = GetEditableRegionFromIndex(indexRegion);
		return editableRegionFromIndex.ServerControlsOnly;
	}

	bool IWebSmartTasksProvider.HasActions()
	{
		DesignerActionListCollection designerActionLists = ((IWebSmartTasksProvider)this).GetDesignerActionLists();
		if (designerActionLists != null && designerActionLists.Count > 0)
		{
			for (int num = designerActionLists.Count - 1; num >= 0; num--)
			{
				DesignerActionList designerActionList = designerActionLists[num];
				if (designerActionList != null)
				{
					DesignerActionItemCollection designerActionItemCollection = null;
					try
					{
						designerActionItemCollection = designerActionList.GetSortedActionItems();
					}
					catch
					{
					}
					if (designerActionItemCollection != null && designerActionItemCollection.Count > 0)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	void IWebSmartTasksProvider.LaunchActionPanel(IntPtr hwndOwner, RECT rcAnchor, bool rtl, out int dockEdge)
	{
		if (_smartTasks != null)
		{
			dockEdge = 0;
			return;
		}
		_smartTasks = new SmartTasks(this, hwndOwner);
		((IWebSmartTasksProvider)this).MoveActionPanel(rcAnchor, rtl, out dockEdge);
		_smartTasks.ShowModeless();
	}

	void IWebSmartTasksProvider.MoveActionPanel(RECT rcAnchor, bool rtl, out int dockEdge)
	{
		if (_smartTasks == null)
		{
			dockEdge = 0;
			return;
		}
		Rectangle rectangleAnchor = new Rectangle(rcAnchor.left, rcAnchor.top, rcAnchor.right - rcAnchor.left, rcAnchor.bottom - rcAnchor.top);
		_smartTasks.ComputePreferredDesktopLocation(rectangleAnchor, rtl, out var edgeToDock);
		dockEdge = (int)edgeToDock;
	}

	void IWebSmartTasksProvider.CloseActionPanel()
	{
		if (_smartTasks != null)
		{
			_smartTasks.Close();
		}
	}

	bool IWebElementDesigner.AllowResize()
	{
		ControlDesigner controlDesigner = Designer as ControlDesigner;
		if (!InTemplateMode)
		{
			if (controlDesigner != null && controlDesigner.AllowResize)
			{
				return base.Control is WebControl;
			}
			return false;
		}
		return true;
	}

	void IWebElementDesigner.UpdateView()
	{
		UpdateView();
	}

	void IWebElementDesigner.SetExtents(object width, object height)
	{
		if (!(base.Control is WebControl component) || InTemplateMode)
		{
			return;
		}
		try
		{
			BlockViewUpdates = true;
			if (width != null)
			{
				Unit unit = new Unit((string)width, CultureInfo.InvariantCulture);
				if (unit.Value > 0.0)
				{
					TypeDescriptor.GetProperties(component)["Width"]?.SetValue(component, unit);
				}
			}
			if (height != null)
			{
				Unit unit2 = new Unit((string)height, CultureInfo.InvariantCulture);
				if (unit2.Value > 0.0)
				{
					TypeDescriptor.GetProperties(component)["Height"]?.SetValue(component, unit2);
				}
			}
		}
		finally
		{
			BlockViewUpdates = false;
		}
		UpdateView();
	}

	object IWebElementDesigner.GetProperty(string propertyName)
	{
		PropertyDescriptor propDesc = null;
		PropertyDescriptor rootPropDesc = null;
		object propTarget = null;
		GetPropertyDescriptor(propertyName, out propDesc, out propTarget, out rootPropDesc);
		return propDesc?.GetValue(propTarget);
	}

	bool IWebElementDesigner.SetProperty(string propertyName, object propertyValue)
	{
		PropertyDescriptor propDesc = null;
		PropertyDescriptor rootPropDesc = null;
		object propTarget = null;
		GetPropertyDescriptor(propertyName, out propDesc, out propTarget, out rootPropDesc);
		if (propDesc == null)
		{
			return false;
		}
		if (propertyValue == null)
		{
			if (!propDesc.CanResetValue(propTarget))
			{
				return false;
			}
		}
		else if (!propDesc.Converter.CanConvertFrom(propertyValue.GetType()))
		{
			return false;
		}
		if (propTarget != base.Control)
		{
			TriggerComponentChangeEvent(base.Control, rootPropDesc, beforeChange: true);
		}
		if (propertyValue == null && propDesc.CanResetValue(propTarget))
		{
			propDesc.ResetValue(propTarget);
		}
		else if (propertyValue is string)
		{
			propDesc.SetValue(propTarget, propDesc.Converter.ConvertFromInvariantString(propertyValue as string));
		}
		else
		{
			propDesc.SetValue(propTarget, propDesc.Converter.ConvertFrom(propertyValue));
		}
		if (propTarget != base.Control)
		{
			TriggerComponentChangeEvent(base.Control, rootPropDesc, beforeChange: false);
		}
		return true;
	}

	void IWebElementDesigner.SetFormatProperty(int propertyId, object propertyValue)
	{
		if (!(base.Control is WebControl component))
		{
			return;
		}
		switch (propertyId)
		{
		case 4096:
			if (propertyValue is string)
			{
				TypeDescriptor.GetProperties(component)["BackColor"]?.SetValue(component, ColorTranslator.FromHtml((string)propertyValue));
			}
			break;
		case 4097:
			if (propertyValue is string)
			{
				TypeDescriptor.GetProperties(component)["ForeColor"]?.SetValue(component, ColorTranslator.FromHtml((string)propertyValue));
			}
			break;
		case 4098:
			SetFontProperty("Bold", propertyValue);
			break;
		case 4099:
			SetFontProperty("Italic", propertyValue);
			break;
		case 4100:
			SetFontProperty("Underline", propertyValue);
			break;
		case 4101:
			SetFontProperty("Name", propertyValue);
			break;
		case 4102:
			if (propertyValue is int)
			{
				SetFontProperty("Size", new FontUnit(Int2FontSize((int)propertyValue)));
			}
			else if (propertyValue is string)
			{
				SetFontProperty("Size", new FontUnit((string)propertyValue, CultureInfo.InvariantCulture));
			}
			break;
		}
	}

	private void TriggerComponentChangeEvent(System.Web.UI.Control selectedControl, PropertyDescriptor propDesc, bool beforeChange)
	{
		IComponentChangeService componentChangeService = (IComponentChangeService)selectedControl.Site.GetService(typeof(IComponentChangeService));
		if (componentChangeService != null)
		{
			if (beforeChange)
			{
				componentChangeService.OnComponentChanging(selectedControl, propDesc);
			}
			else
			{
				componentChangeService.OnComponentChanged(selectedControl, propDesc, null, null);
			}
		}
	}

	private void GetPropertyDescriptor(string propertyName, out PropertyDescriptor propDesc, out object propTarget, out PropertyDescriptor rootPropDesc)
	{
		Type type = base.Control.GetType();
		PropertyInfo propertyInfo = null;
		FieldInfo fieldInfo = null;
		object obj = base.Control;
		rootPropDesc = null;
		propDesc = null;
		propTarget = null;
		int num = 0;
		string text = null;
		while (num < propertyName.Length)
		{
			int num2 = propertyName.IndexOf('-', num);
			if (num2 < 0)
			{
				text = propertyName.Substring(num);
				num = propertyName.Length;
			}
			else
			{
				text = propertyName.Substring(num, num2 - num);
				num = num2 + 1;
			}
			BindingFlags bindingFlags = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public;
			try
			{
				propertyInfo = type.GetProperty(text, bindingFlags);
			}
			catch (AmbiguousMatchException)
			{
				bindingFlags |= BindingFlags.DeclaredOnly;
				propertyInfo = type.GetProperty(text, bindingFlags);
			}
			propTarget = obj;
			if (propertyInfo != null)
			{
				obj = propertyInfo.GetValue(propTarget, null);
				type = propertyInfo.PropertyType;
				text = propertyInfo.Name;
			}
			else
			{
				fieldInfo = type.GetField(text, bindingFlags);
				if (!(fieldInfo != null))
				{
					break;
				}
				obj = fieldInfo.GetValue(propTarget);
				type = fieldInfo.FieldType;
				text = fieldInfo.Name;
			}
			if (!IsTypeCLSCompliant(type))
			{
				throw new HttpException(string.Format(CultureInfo.InvariantCulture, SR.GetString(SR.Ids.PropertyNotClsCompliant, CultureInfo.CurrentUICulture), new object[3]
				{
					propertyName,
					base.Control.GetType().FullName,
					type.FullName
				}));
			}
			if (text != null && rootPropDesc == null)
			{
				rootPropDesc = TypeDescriptor.GetProperties(propTarget)[text];
			}
		}
		propDesc = TypeDescriptor.GetProperties(propTarget)[text];
	}

	private static bool IsTypeCLSCompliant(Type type)
	{
		if (type == typeof(sbyte) || type == typeof(TypedReference) || type == typeof(ushort) || type == typeof(uint) || type == typeof(ulong) || type == typeof(UIntPtr))
		{
			return false;
		}
		return true;
	}

	private string GetExplicitExpression(string expression)
	{
		string result = null;
		if (!string.IsNullOrEmpty(expression))
		{
			Match match = EvalRegex.Match(expression);
			if (match.Success && string.Compare("resources", match.Groups["expressionPrefix"].Value, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				result = match.Groups["expressionPrefix"].Value.Trim() + ":" + match.Groups["code"].Value.Trim();
			}
		}
		return result;
	}

	void IWebElementDesigner.OnSetAttribute(string attributeName, string attributeValue)
	{
		PropertyDescriptor propDesc = null;
		PropertyDescriptor rootPropDesc = null;
		object propTarget = null;
		GetPropertyDescriptor(attributeName, out propDesc, out propTarget, out rootPropDesc);
		if (propDesc != null)
		{
			if (propDesc.IsReadOnly)
			{
				throw new ArgumentException("attributeName");
			}
			if (propTarget != base.Control)
			{
				TriggerComponentChangeEvent(base.Control, rootPropDesc, beforeChange: true);
			}
			if (attributeValue == null && propDesc.CanResetValue(propTarget))
			{
				propDesc.ResetValue(propTarget);
			}
			else
			{
				string explicitExpression = GetExplicitExpression(attributeValue);
				ExpressionBindingCollection expressions = ((IExpressionsAccessor)propTarget).Expressions;
				expressions.Remove(attributeName);
				if (explicitExpression != null)
				{
					int num = explicitExpression.IndexOf(":");
					string expressionPrefix = explicitExpression.Substring(0, num);
					string expression = explicitExpression.Substring(num + 1);
					object value = null;
					ExpressionEditor expressionEditor = ExpressionEditor.GetExpressionEditor(expressionPrefix, base.DocumentDesigner);
					if (expressionEditor != null)
					{
						value = expressionEditor.EvaluateExpression(expression, null, typeof(string), base.DesignerHost);
					}
					propDesc.SetValue(propTarget, value);
					ExpressionBinding binding = new ExpressionBinding(attributeName, propDesc.PropertyType, expressionPrefix, expression);
					expressions.Add(binding);
				}
				else
				{
					propDesc.SetValue(propTarget, propDesc.Converter.ConvertFromInvariantString(attributeValue));
				}
			}
			if (propTarget != base.Control)
			{
				TriggerComponentChangeEvent(base.Control, rootPropDesc, beforeChange: false);
			}
		}
		else if (base.Control is WebControl webControl)
		{
			if (attributeValue == null)
			{
				webControl.Attributes.Remove(attributeName);
			}
			else
			{
				webControl.Attributes[attributeName] = attributeValue;
			}
			UpdateView();
		}
		else if (attributeValue != null)
		{
			throw new ArgumentException("attributeName");
		}
	}

	void IWebElementDesigner.SetDesignTimeAttribute(string attributeName, object attributeValue)
	{
		if (attributeName == "_MWD_CurrentTemplate")
		{
			_templateEditingUI.SwitchTemplate(attributeValue as string);
		}
		else
		{
			StateDictionary[attributeName] = attributeValue;
		}
	}

	void IWebElementDesigner.OnClick(int indexRegion, POINT pt)
	{
		Utils.ValidateIndex("indexRegion", indexRegion, -1, _viewRendering.Regions.Count);
		DesignerRegion designerRegion = null;
		if (indexRegion >= 0)
		{
			designerRegion = GetRegionFromIndex(indexRegion);
			if (designerRegion is EditableDesignerRegion)
			{
				designerRegion = null;
			}
		}
		Point pt2 = new Point(pt.x, pt.y);
		FireClickHandler(designerRegion, pt2);
	}

	void IWebElementDesigner.OnPaint(IntPtr hDC, RECT rcBounds)
	{
		FirePaintHandler(clipRect: new Rectangle(rcBounds.left, rcBounds.top, rcBounds.right - rcBounds.left, rcBounds.bottom - rcBounds.top), graphics: Graphics.FromHdc(hDC));
	}

	string[] IWebElementDesigner.GetVerbDisplayNames()
	{
		DesignerVerbCollection designerVisibleVerbs = GetDesignerVisibleVerbs();
		string[] array = new string[designerVisibleVerbs.Count];
		int num = 0;
		foreach (DesignerVerb item in designerVisibleVerbs)
		{
			array[num] = item.Text;
			num++;
		}
		return array;
	}

	void IWebElementDesigner.ExecuteVerb(int indexVerb)
	{
		DesignerVerbCollection designerVisibleVerbs = GetDesignerVisibleVerbs();
		if (designerVisibleVerbs == null)
		{
			throw new InvalidOperationException();
		}
		Utils.ValidateIndex("indexVerb", indexVerb, 0, designerVisibleVerbs.Count);
		designerVisibleVerbs[indexVerb].Invoke();
	}

	private DesignerVerbCollection GetDesignerVisibleVerbs()
	{
		DesignerVerbCollection designerVerbCollection = new DesignerVerbCollection();
		DesignerVerbCollection designerVerbCollection2 = null;
		if (Designer != null)
		{
			designerVerbCollection2 = Designer.Verbs;
			if (designerVerbCollection2 == null || designerVerbCollection2.Count == 0)
			{
				designerVerbCollection2 = new DesignerVerbCollection();
			}
			IComponent component = Designer.Component;
			DesignerActionService designerActionService = (DesignerActionService)component.Site.GetService(typeof(DesignerActionService));
			if (designerActionService != null)
			{
				DesignerActionListCollection componentActions = designerActionService.GetComponentActions(component);
				foreach (DesignerActionList item in componentActions)
				{
					DesignerActionItemCollection designerActionItemCollection = null;
					try
					{
						designerActionItemCollection = item.GetSortedActionItems();
					}
					catch
					{
					}
					if (designerActionItemCollection == null)
					{
						continue;
					}
					for (int i = 0; i < designerActionItemCollection.Count; i++)
					{
						if (designerActionItemCollection[i] is DesignerActionMethodItem { IncludeAsDesignerVerb: not false } designerActionMethodItem)
						{
							WebFormActionMethodItem webFormActionMethodItem = new WebFormActionMethodItem(designerActionMethodItem);
							EventHandler handler = webFormActionMethodItem.Invoke;
							DesignerVerb value = new DesignerVerb(designerActionMethodItem.DisplayName, handler);
							designerVerbCollection2.Add(value);
						}
					}
				}
			}
			if (designerVerbCollection2 != null)
			{
				for (int j = 0; j < designerVerbCollection2.Count; j++)
				{
					if (designerVerbCollection2[j].Visible)
					{
						designerVerbCollection.Add(designerVerbCollection2[j]);
					}
				}
			}
		}
		return designerVerbCollection;
	}

	string IControlDesignerTag.GetAttribute(string name)
	{
		RejectCrossThreadCall();
		return base.Element.GetAttribute(name);
	}

	string IControlDesignerTag.GetContent()
	{
		RejectCrossThreadCall();
		return base.Element.GetInnerHtml();
	}

	string IControlDesignerTag.GetOuterContent()
	{
		if (_gettingAutoFormatPreview)
		{
			return null;
		}
		RejectCrossThreadCall();
		return base.Element.GetOuterHtml();
	}

	void IControlDesignerTag.RemoveAttribute(string name)
	{
		RejectCrossThreadCall();
		base.Element.SetAttribute(name, null);
	}

	void IControlDesignerTag.SetAttribute(string name, string value)
	{
		RejectCrossThreadCall();
		base.Element.SetAttribute(name, value);
	}

	void IControlDesignerTag.SetContent(string content)
	{
		RejectCrossThreadCall();
		base.Element.SetInnerHtml(content);
	}

	void IControlDesignerTag.SetDirty(bool dirty)
	{
		RejectCrossThreadCall();
		_fControlIsDirty = dirty;
	}

	Rectangle IControlDesignerView.GetBounds(DesignerRegion region)
	{
		RejectCrossThreadCall();
		RECT regionBounds = base.Element.GetRegionBounds(GetIndexFromRegion(region));
		return new Rectangle(regionBounds.left, regionBounds.top, regionBounds.right - regionBounds.left, regionBounds.bottom - regionBounds.top);
	}

	void IControlDesignerView.Invalidate(Rectangle rectangle)
	{
		RejectCrossThreadCall();
		RECT rc = new RECT
		{
			left = rectangle.Left,
			right = rectangle.Right,
			top = rectangle.Top,
			bottom = rectangle.Bottom
		};
		base.Element.Invalidate(rc);
	}

	void IControlDesignerView.SetFlags(ViewFlags viewFlags, bool setFlag)
	{
		RejectCrossThreadCall();
		if (setFlag)
		{
			_viewFlags |= viewFlags;
		}
		else
		{
			_viewFlags &= ~viewFlags;
		}
	}

	void IControlDesignerView.Update()
	{
		UpdateView();
	}

	void IControlDesignerView.SetRegionContent(EditableDesignerRegion region, string content)
	{
	}

	void IControlDesignerBehavior.OnTemplateModeChanged()
	{
	}

	internal void RequestProxyUpdates()
	{
		IRemoteAuthoringService theRemoteAuthoringService = base.DocumentDesigner.TheRemoteAuthoringService;
		if (theRemoteAuthoringService != null)
		{
			theRemoteAuthoringService.BatchControlUpdate(base.DocumentDesigner, this);
			theRemoteAuthoringService.RequestBatchedUpdates();
		}
	}
}
