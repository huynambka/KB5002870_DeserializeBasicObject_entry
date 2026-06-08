using System.Xml;

namespace Microsoft.Office.Server.Search.Administration;

internal class TAUC : StaticRank
{
	private int _iCountOfPids;

	private int _iBestPid;

	public int CountOfPids => _iCountOfPids;

	public int BestPid => _iBestPid;

	public TAUC(XmlNode xmlFeature, XmlNode xmlRankingModel, XmlNode xmlRankingModelFeature)
		: base(xmlFeature, xmlRankingModel, xmlRankingModelFeature)
	{
		_iCountOfPids = int.Parse(xmlFeature.Attributes["CountOfPids"].Value);
		_iBestPid = int.Parse(xmlFeature.Attributes["BestPid"].Value);
	}
}
