using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DummyKpiGraphicSetProvider : IKpiGraphicSetProvider
{
	public IKpiGraphicSet GetGraphicSet(string serverDescriptor)
	{
		DummyKpiGraphicSet dummyKpiGraphicSet = new DummyKpiGraphicSet();
		dummyKpiGraphicSet.ServerDescriptor = serverDescriptor;
		return dummyKpiGraphicSet;
	}

	public IKpiGraphicSet GetDefaultStatusGraphicSet()
	{
		throw new NotImplementedException();
	}

	public IKpiGraphicSet GetDefaultTrendGraphicSet()
	{
		throw new NotImplementedException();
	}
}
