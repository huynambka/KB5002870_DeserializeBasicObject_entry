using System.Collections.Generic;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public interface IClientConnectable
{
	string AssemblyQualifiedName { get; }

	string ClientID { get; }

	string ID { get; }

	WebPartContext WebPartContext { get; }

	bool IsProviderSelectionsViewState { get; }

	List<string> InUseProviderParameterNames { get; }

	bool Hidden { get; }

	string VisibilityParameterName { get; }

	void LoadConfiguration(object configuration);

	object SaveConfiguration();

	void LoadLegacyFilterSelections(string consumerInputs);

	void LoadProviderSelections(Dictionary<string, List<string>> selections);

	string SerializeLegacyFilterSelectionsToJson();

	Dictionary<string, List<string>> SaveProviderParameterSelections();

	void LoadClientViewState(Dictionary<string, string> viewState);

	Dictionary<string, string> SaveClientViewState();

	void Initialize(string id, string clientId, object configuration);

	void OnInitContent();

	void OnInitProvider();

	void OnPreRenderContent();

	void RenderContent(HtmlTextWriter htmlTextWriter, StringWriter scriptStringWriter, Unit availableHeight, Unit availableWidth, out string htmlDomElementId);
}
