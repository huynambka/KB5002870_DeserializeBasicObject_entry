using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices.Hosting;

[Guid("45BF1B3B-4C61-4681-89A5-29D9D43C462A")]
public interface IHostMaterializationService
{
	bool SitingBlocked { get; }

	void MaterializeComponent(IComponent component, object parent);

	void DematerializeComponent(IComponent component, object parent);

	void UpdateMaterialization(IComponent component, bool updatePermanently);
}
