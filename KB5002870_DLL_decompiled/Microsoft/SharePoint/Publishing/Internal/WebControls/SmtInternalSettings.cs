using System.Collections.Specialized;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtInternalSettings : ParameterCollection
{
	private Control controltoapply;

	internal Control ControlToApply
	{
		get
		{
			return controltoapply;
		}
		set
		{
			controltoapply = value;
		}
	}

	private SmtInternalSettings()
	{
	}

	internal static SmtInternalSettings RequestInstance()
	{
		if (HttpContext.Current.Items["SmtSettingsSingleton"] == null)
		{
			HttpContext.Current.Items["SmtSettingsSingleton"] = new SmtInternalSettings();
		}
		return HttpContext.Current.Items["SmtSettingsSingleton"] as SmtInternalSettings;
	}

	internal IOrderedDictionary GetValues()
	{
		return GetValues(HttpContext.Current, ControlToApply);
	}

	internal void UpdateValues()
	{
		UpdateValues(HttpContext.Current, ControlToApply);
	}

	internal bool Contains(string parmname)
	{
		for (int i = 0; i < base.Count; i = checked(i + 1))
		{
			ControlParameter controlParameter = base[i] as ControlParameter;
			if (controlParameter.Name == parmname)
			{
				return true;
			}
		}
		return false;
	}
}
