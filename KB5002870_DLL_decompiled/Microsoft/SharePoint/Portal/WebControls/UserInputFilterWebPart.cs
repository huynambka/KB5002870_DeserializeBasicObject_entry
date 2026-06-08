using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class UserInputFilterWebPart : SPSlicerBaseWebPart, IApplyAbleFilter
{
	private IDefaultFilterValue defaultProvider;

	private string defaultValue = string.Empty;

	private bool requireSelection;

	private string[] personalizedDefaults;

	private string[] personalizedDefaultsRequestCache;

	private bool isPersonalizedDefaultsRequestCacheLoaded;

	private short? filterControlWidth;

	private bool? shouldUseDefaultValues;

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	protected abstract bool AutoPostBack { get; set; }

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual string DefaultValue
	{
		get
		{
			return defaultValue;
		}
		set
		{
			defaultValue = ((value != null) ? value : string.Empty);
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool RequireSelection
	{
		get
		{
			return requireSelection;
		}
		set
		{
			requireSelection = value;
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.User)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string[] PersonalizedDefaults
	{
		get
		{
			return personalizedDefaults;
		}
		set
		{
			personalizedDefaults = value;
		}
	}

	[DefaultValue("")]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public virtual string FilterMainControlWidthPixels
	{
		get
		{
			if (!filterControlWidth.HasValue || filterControlWidth.Value <= 0)
			{
				return "0";
			}
			return filterControlWidth.Value.ToString(CultureInfo.InvariantCulture);
		}
		set
		{
			if (!short.TryParse(value, out var result))
			{
				result = 0;
			}
			filterControlWidth = ((result <= 0) ? ((short?)null) : new short?(result));
		}
	}

	protected Unit FilterMainControlWidth
	{
		get
		{
			if (filterControlWidth.HasValue)
			{
				return Unit.Pixel(filterControlWidth.Value);
			}
			if (((WebPart)(object)this).Zone == null || ((WebPart)(object)this).Zone.LayoutOrientation == Orientation.Horizontal)
			{
				return Unit.Pixel(200);
			}
			return FilterMainControlDefaultWidth;
		}
	}

	protected virtual Unit FilterMainControlDefaultWidth => Unit.Percentage(100.0);

	protected bool ShouldUseDefaultValues
	{
		get
		{
			if (!shouldUseDefaultValues.HasValue)
			{
				string[] externalValues = GetExternalValues();
				if (externalValues == null)
				{
					shouldUseDefaultValues = false;
				}
				else
				{
					string[] array = (string[])((Control)(object)this).ViewState["PreviousExternals"];
					if (array == null || array.Length != externalValues.Length)
					{
						shouldUseDefaultValues = true;
					}
					else
					{
						shouldUseDefaultValues = false;
						for (int i = 0; i < array.Length; i = checked(i + 1))
						{
							if (!string.Equals(array[i], externalValues[i], StringComparison.Ordinal))
							{
								shouldUseDefaultValues = true;
								break;
							}
						}
					}
				}
			}
			return shouldUseDefaultValues.Value;
		}
	}

	private IEnumerable<Control> AllPageControls
	{
		get
		{
			Stack<ControlCollection> controlsStack = new Stack<ControlCollection>();
			for (ControlCollection controls = ((Control)(object)this).Page.Controls; controls != null; controls = ((controlsStack.Count > 0) ? controlsStack.Pop() : null))
			{
				foreach (Control control in controls.OfType<Control>())
				{
					yield return control;
					controlsStack.Push(control.Controls);
				}
			}
		}
	}

	private string[] RequestCachedPersonalizedDefaults
	{
		get
		{
			if (!isPersonalizedDefaultsRequestCacheLoaded && base.WebPartManager != null)
			{
				if (((WebPartManager)(object)base.WebPartManager).Personalization.Scope == PersonalizationScope.Shared)
				{
					SPLimitedWebPartManager val;
					try
					{
						val = GetLimitedWebPartManager(PersonalizationScope.User);
					}
					catch (ArgumentException)
					{
						val = null;
					}
					catch (IOException)
					{
						val = null;
					}
					if (val != null)
					{
						if (val.WebParts[((Control)(object)this).ID] is UserInputFilterWebPart userInputFilterWebPart)
						{
							personalizedDefaultsRequestCache = userInputFilterWebPart.personalizedDefaults;
						}
						val.Dispose();
					}
				}
				else
				{
					personalizedDefaultsRequestCache = personalizedDefaults;
				}
				isPersonalizedDefaultsRequestCacheLoaded = true;
			}
			return personalizedDefaultsRequestCache;
		}
		set
		{
			personalizedDefaultsRequestCache = value;
			isPersonalizedDefaultsRequestCacheLoaded = true;
		}
	}

	public void SaveCurrentChoicesAsPersonalized()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		try
		{
			string[] array = GetUserSelectedExternalValues();
			if (array == null)
			{
				array = new string[0];
			}
			PersonalizedDefaults = array;
			RequestCachedPersonalizedDefaults = array;
			if ((int)base.WebPartManager.GetPermissions((WebPart)(object)this) != 2 && ((WebPartManager)(object)base.WebPartManager).Personalization.Scope == PersonalizationScope.User)
			{
				((WebPart)this).SaveProperties = true;
				return;
			}
			SPLimitedWebPartManager limitedWebPartManager = GetLimitedWebPartManager(PersonalizationScope.User);
			try
			{
				if (limitedWebPartManager.WebParts[((Control)(object)this).ID] is UserInputFilterWebPart userInputFilterWebPart)
				{
					userInputFilterWebPart.PersonalizedDefaults = array;
					limitedWebPartManager.SaveChanges((WebPart)(object)userInputFilterWebPart);
				}
			}
			finally
			{
				((IDisposable)limitedWebPartManager)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(962753143u, ULSCat.msoulscat_SPS_BusinessData, ex);
			base.MessagePanel.AddMessage(MessageKind.Error, LocStringId.UserInputFilter_CantSaveDefaultValueError);
		}
	}

	[LocalizableConnectionConsumer("Filters_DefaultFilterValueConnectionLabel", "IDefaultFilterValue")]
	public void SetDefaultFilterValueProvider(IDefaultFilterValue provider)
	{
		if (provider != null)
		{
			defaultProvider = provider;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (base.WebPartManager == null || !((WebPartManager)(object)base.WebPartManager).DisplayMode.AllowPageDesign)
		{
			string text = "<b>" + SPHttpUtility.HtmlEncode(base.FilterName) + "</b><br/>";
			base.Controls.Add(new LiteralControl(text));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		((WebPart)(object)this).Hidden = base.WebPartManager != null && !((WebPartManager)(object)base.WebPartManager).DisplayMode.AllowPageDesign && !FilterConfigured;
		if (FilterConfigured && RequireSelection && (ParameterValues == null || ParameterValues.Count == 0))
		{
			base.MessagePanel.AddMessage(MessageKind.Error, LocStringId.SlicerBase_ValueRequired);
		}
		((Control)(object)this).ViewState["PreviousExternals"] = GetExternalValues();
		bool autoPostBack = true;
		foreach (Control allPageControl in AllPageControls)
		{
			if (allPageControl is ApplyFiltersWebPart { ShowApplyFiltersButton: not false })
			{
				autoPostBack = false;
				break;
			}
		}
		AutoPostBack = autoPostBack;
		base.OnPreRender(e);
	}

	protected string[] GetEffectiveDefaultValues()
	{
		string[] array = ExternalValuesToFilterValues(GetExternalValues());
		if (array != null && array.Length > 1 && !AllowMultipleValues)
		{
			array = new string[1] { array[0] };
		}
		return array;
	}

	protected virtual string[] GetExternalValues()
	{
		if (base.WebPartManager == null)
		{
			return null;
		}
		string[] array = GetQueryStringExternalValues();
		if (array == null)
		{
			array = RequestCachedPersonalizedDefaults;
		}
		if (array == null && defaultProvider != null)
		{
			string text = defaultProvider.DefaultValue;
			if (text != null)
			{
				array = new string[1] { text };
			}
		}
		if (array == null)
		{
			string text2 = DefaultValue;
			if (!string.IsNullOrEmpty(text2))
			{
				array = new string[1] { text2 };
			}
		}
		if (array != null && array.Length == 0)
		{
			array = null;
		}
		return array;
	}

	protected abstract string[] GetUserSelectedValues();

	protected sealed override string[] GetFilterValues()
	{
		string[] array = GetUserSelectedValues();
		if (array == null && ShouldUseDefaultValues)
		{
			array = GetEffectiveDefaultValues();
		}
		return array;
	}

	protected string[] GetQueryStringExternalValues()
	{
		string[] array = ((Control)(object)this).Context.Request.QueryString.GetValues(base.FilterName);
		if (array != null && array.Length == 0)
		{
			array = null;
		}
		return array;
	}

	protected virtual string[] ExternalValuesToFilterValues(string[] externalValues)
	{
		return externalValues;
	}

	protected virtual string[] GetUserSelectedExternalValues()
	{
		return GetUserSelectedValues();
	}

	protected static SPLimitedWebPartManager GetLimitedWebPartManager(PersonalizationScope scope)
	{
		return SPContext.Current.Web.GetLimitedWebPartManager(SPAlternateUrl.ContextUri.AbsoluteUri, scope);
	}
}
