using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.Web.UI.Design.MobileControls;
using System.Web.UI.MobileControls;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.Web.Design.Interop;

namespace Microsoft.Web.Design;

[ToolboxItemFilter("System.Web.UI.MobileControls")]
internal class MobileWebFormDesigner : WebFormDesigner, IMobileWebFormServices
{
	private MobilePage _mobilePage;

	private MobileUserControl _mobileUserControl;

	private HybridDictionary _cachedObjects;

	private bool _showNonMobileControlWarning = true;

	private IDictionary CachedObjects
	{
		get
		{
			if (_cachedObjects == null)
			{
				_cachedObjects = new HybridDictionary(caseInsensitive: false);
			}
			return _cachedObjects;
		}
	}

	object IMobileWebFormServices.GetCache(string controlID, object key)
	{
		if (controlID != null && controlID.Length > 0 && key != null)
		{
			return ((IDictionary)CachedObjects[controlID])?[key];
		}
		return null;
	}

	void IMobileWebFormServices.SetCache(string controlID, object key, object value)
	{
		if (controlID == null || controlID.Length <= 0 || key == null)
		{
			return;
		}
		IDictionary dictionary = (IDictionary)CachedObjects[controlID];
		if (value != null)
		{
			if (dictionary == null)
			{
				dictionary = new HybridDictionary(caseInsensitive: false);
				CachedObjects[controlID] = dictionary;
			}
			dictionary[key] = value;
		}
		else
		{
			dictionary?.Remove(key);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (_designerHost != null)
		{
			base.LoadComplete -= OnLoadComplete;
		}
		base.Dispose(disposing);
	}

	private bool InTemplateFrame(ElementDesigner elemDesigner)
	{
		IWebElement webElement = elemDesigner.Element;
		while (webElement != null)
		{
			if (webElement.GetParentDesigner(out var _) is ElementDesigner elementDesigner)
			{
				if (elementDesigner.InTemplateMode)
				{
					return true;
				}
				webElement = elementDesigner.Element;
			}
			else
			{
				webElement = null;
			}
		}
		return false;
	}

	private bool CanPlaceInMobilePage(System.Web.UI.Control control)
	{
		if (Component is MobileUserControl)
		{
			return true;
		}
		if (control == null || control is MobileControl || control is DeviceSpecific || control is System.Web.UI.UserControl)
		{
			return true;
		}
		return false;
	}

	public override void Initialize(IComponent component)
	{
		base.Initialize(component);
		base.LoadComplete += OnLoadComplete;
	}

	protected override void InitializeRootComponent()
	{
		try
		{
			DummySite dummySite = null;
			if (Component is MobilePage)
			{
				_mobilePage = (MobilePage)Component;
			}
			else
			{
				_mobilePage = new MobilePage();
				dummySite = (DummySite)(_mobilePage.Site = new DummySite(_designerHost, _mobilePage));
			}
			_mobilePage.DesignerInitialize();
			if (dummySite != null)
			{
				_mobileUserControl = (MobileUserControl)Component;
				System.Web.UI.MobileControls.Form form = new System.Web.UI.MobileControls.Form();
				_mobilePage.Controls.Add(form);
				form.Controls.Add(_mobileUserControl);
				_mobileUserControl.DesignerInitialize();
			}
		}
		catch
		{
		}
	}

	internal override void OnControlCreated(System.Web.UI.Control control)
	{
		if (control == null)
		{
			return;
		}
		ElementDesigner elementDesigner = ElementDesigner.GetElementDesigner(control);
		if (_showNonMobileControlWarning && elementDesigner != null && !CanPlaceInMobilePage(control) && !InTemplateFrame(elementDesigner))
		{
			if (IsLoading)
			{
				_showNonMobileControlWarning = false;
			}
			else
			{
				ShowWarningMessageBox(loadTime: false);
			}
		}
	}

	private void OnLoadComplete(object source, EventArgs e)
	{
		if (!_showNonMobileControlWarning)
		{
			_showNonMobileControlWarning = true;
			ShowWarningMessageBox(loadTime: true);
		}
	}

	private bool HtmlRequiresUpdateOnRefreshPageView(System.Web.UI.Control control)
	{
		if (control is StyleSheet)
		{
			return false;
		}
		return true;
	}

	void IMobileWebFormServices.RefreshPageView()
	{
		System.Web.UI.Control rootControl = ((_mobileUserControl == null) ? ((TemplateControl)_mobilePage) : ((TemplateControl)_mobileUserControl));
		UpdateRenderingRecursive(rootControl);
	}

	void IMobileWebFormServices.UpdateRenderingRecursive(System.Web.UI.Control rootControl)
	{
		UpdateRenderingRecursive(rootControl);
	}

	private void UpdateRenderingRecursive(System.Web.UI.Control rootControl)
	{
		foreach (System.Web.UI.Control control in rootControl.Controls)
		{
			if (_designerHost.GetDesigner(control) is IMobileDesigner mobileDesigner && HtmlRequiresUpdateOnRefreshPageView(control))
			{
				try
				{
					mobileDesigner.UpdateRendering();
				}
				catch (Exception)
				{
				}
			}
			UpdateRenderingRecursive(control);
		}
	}

	void IMobileWebFormServices.ClearUndoStack()
	{
	}

	private void ShowWarningMessageBox(bool loadTime)
	{
		MessageBoxOptions messageBoxOptions = (MessageBoxOptions)0;
		IWin32Window owner = null;
		IUIService iUIService = null;
		IServiceProvider site = Component.Site;
		string text = ((!loadTime) ? SR.GetString(SR.Ids.NonMobileControlCreatedWarning, CultureInfo.CurrentUICulture) : SR.GetString(SR.Ids.NonMobileControlOnPageWarning, CultureInfo.CurrentUICulture));
		if (site != null && site.GetService(typeof(IUIService)) is IUIService iUIService2)
		{
			owner = iUIService2.GetDialogOwnerWindow();
		}
		if (Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			messageBoxOptions |= MessageBoxOptions.RightAlign;
			messageBoxOptions |= MessageBoxOptions.RtlReading;
		}
		MessageBox.Show(owner, text, SR.GetString(SR.Ids.MobileMessageBoxTitle, CultureInfo.CurrentUICulture), MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, messageBoxOptions);
	}
}
