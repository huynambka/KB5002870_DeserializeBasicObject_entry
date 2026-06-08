using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Publishing.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public class ClientEditorPart : EditorPart
{
	private const string ValidationGroup = "ClientEditorPartValidators";

	private AssetUrlSelector location;

	private CustomValidator locationValidator;

	private readonly Func<RepositoryLocation, FirstClassElement> retrieveItem;

	private readonly string contentType;

	public ClientEditorPart(string contentType, Func<RepositoryLocation, FirstClassElement> retrieveItem)
	{
		this.retrieveItem = retrieveItem;
		this.contentType = contentType;
	}

	protected override void CreateChildControls()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		AssetUrlSelector val = new AssetUrlSelector();
		val.AllowExternalUrls = false;
		val.ButtonType = ButtonType.Image;
		val.DefaultOpenLocationUrl = "~Site/";
		val.DefaultToLastUsedLocation = true;
		((Control)(object)val).ID = ID;
		val.AutoPostBack = false;
		location = val;
		Controls.Add(new LiteralControl(InternalHelper.GetString("ClientEditorPart_Location")));
		Controls.Add((Control)(object)location);
		locationValidator = new CustomValidator
		{
			ID = "LocationValidator",
			ValidationGroup = "ClientEditorPartValidators",
			Display = ValidatorDisplay.Dynamic,
			EnableClientScript = false,
			ErrorMessage = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("ClientEditorPart_InvalidLocation"), new object[1] { contentType })
		};
		locationValidator.ServerValidate += delegate(object sender, ServerValidateEventArgs args)
		{
			args.IsValid = ValidateLocation(location.AssetUrl);
		};
		Controls.Add(locationValidator);
	}

	private bool ValidateLocation(string assetUrl)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		bool result = true;
		if (!string.IsNullOrEmpty(assetUrl))
		{
			try
			{
				RepositoryLocation val = new RepositoryLocation(InternalHelper.ReformatLocation(assetUrl));
				val.Validate();
				FirstClassElement val2 = retrieveItem(val);
				if (val2 == null)
				{
					result = false;
				}
			}
			catch (Exception)
			{
				result = false;
			}
		}
		return result;
	}

	public override bool ApplyChanges()
	{
		EnsureChildControls();
		bool flag = true;
		Page.Validate("ClientEditorPartValidators");
		foreach (IValidator validator in Page.GetValidators("ClientEditorPartValidators"))
		{
			validator.Validate();
			flag = flag && validator.IsValid;
		}
		if (flag)
		{
			ClientWebPart clientWebPart = (ClientWebPart)base.WebPartToEdit;
			clientWebPart.LocationUrl = InternalHelper.ReformatLocation(location.AssetUrl);
		}
		return flag;
	}

	public override void SyncChanges()
	{
		EnsureChildControls();
		ClientWebPart clientWebPart = (ClientWebPart)base.WebPartToEdit;
		location.AssetUrl = clientWebPart.LocationUrl;
	}
}
