using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class PostViewConversionSqm
{
	private XPathAnalysisSQMData _xpathSqmData;

	private bool _usesStarDateFormat;

	private bool _usesCultureFallback;

	private int _topLevelSectionNoInDocUi;

	internal XPathAnalysisSQMData XPathAnalysisSQMData => _xpathSqmData;

	internal bool UsesStarDateFormat
	{
		get
		{
			return _usesStarDateFormat;
		}
		set
		{
			_usesStarDateFormat = value;
		}
	}

	internal bool UsesCultureFallback
	{
		get
		{
			return _usesCultureFallback;
		}
		set
		{
			_usesCultureFallback = value;
		}
	}

	internal PostViewConversionSqm(Solution solution)
	{
		_xpathSqmData = new XPathAnalysisSQMData(solution);
	}

	internal void IncrementTopLevelInDocUi()
	{
		_topLevelSectionNoInDocUi--;
	}

	internal void IncrementTopLevelSection()
	{
		_topLevelSectionNoInDocUi++;
	}

	internal void AddToSQM()
	{
		_xpathSqmData.AddToSQM();
		if (_usesCultureFallback)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSFORMLOCALEFALLBACKCOUNT);
			if (_usesStarDateFormat)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSDATEFORMATFALLBACKCOUNT);
			}
		}
		if (_topLevelSectionNoInDocUi > 0)
		{
			InfoPathSqm.Increment(SQMDP.DATAID_IPFSCONTROLTOPLEVELSECTIONSWITHUITURNEDOFF, (uint)_topLevelSectionNoInDocUi);
		}
	}
}
