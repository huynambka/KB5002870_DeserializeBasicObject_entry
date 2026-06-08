using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class VersionUpgrade : ISolutionComponent, IBinarySerializable
{
	private Solution _solution;

	private bool _documentVersionUpgradeDefined;

	private bool _useScriptHandler;

	private string _upgradeXsl;

	private string _minVersionToUpgrade;

	private string _maxVersionToUpgrade;

	internal bool DocumentVersionUpgradeDefined => _documentVersionUpgradeDefined;

	internal bool UseScriptHandler => _useScriptHandler;

	internal string UpgradeXsl => _upgradeXsl;

	internal string MinVersionToUpgrade => _minVersionToUpgrade;

	internal string MaxVersionToUpgrade => _maxVersionToUpgrade;

	internal VersionUpgrade(Solution solution)
	{
		_solution = solution;
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:documentVersionUpgrade", solutionNamespaceManager);
		if (xPathNavigator == null)
		{
			return;
		}
		xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:documentVersionUpgrade/xsf:useTransform", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_upgradeXsl = xPathNavigator.GetAttribute("transform", string.Empty);
			if (!string.IsNullOrEmpty(_upgradeXsl))
			{
				_documentVersionUpgradeDefined = true;
				if (!_solution.Files.ContainsKey(_upgradeXsl))
				{
					_solution.ConverterLog.Add(ConverterLogId.ConverterErrorVersionUpgradeXslMissing, ConverterLogLocation.Manifest(xPathNavigator));
				}
				_minVersionToUpgrade = xPathNavigator.GetAttribute("minVersionToUpgrade", string.Empty);
				_maxVersionToUpgrade = xPathNavigator.GetAttribute("maxVersionToUpgrade", string.Empty);
			}
		}
		xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:documentVersionUpgrade/xsf:useScriptHandler", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_documentVersionUpgradeDefined = true;
			_useScriptHandler = true;
		}
	}

	internal static VersionComparisonResult CompareDocumentSolutionVersion(string stringDocumentVersion, string stringSolutionVersion)
	{
		if (!string.IsNullOrEmpty(stringDocumentVersion))
		{
			try
			{
				Version value = new Version(stringSolutionVersion);
				Version version = new Version(stringDocumentVersion);
				int num = version.CompareTo(value);
				if (num == 0)
				{
					return VersionComparisonResult.Same;
				}
				if (num > 0)
				{
					return VersionComparisonResult.GraterThen;
				}
				if (num < 0)
				{
					return VersionComparisonResult.LessThen;
				}
				return VersionComparisonResult.Same;
			}
			catch (FormatException)
			{
				ULS.ShipAssertTag(1831954739u, ULSCat.msoulscat_formservices_runtime, false, "Badly formatted solution version, cannot compare to determine if upgrade is needed");
			}
		}
		return VersionComparisonResult.Error;
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_documentVersionUpgradeDefined);
		writer.Write(_useScriptHandler);
		writer.WriteStringOrNull(_upgradeXsl);
		writer.WriteStringOrNull(_minVersionToUpgrade);
		writer.WriteStringOrNull(_maxVersionToUpgrade);
	}

	public virtual void Deserialize(EnhancedBinaryReader reader)
	{
		_documentVersionUpgradeDefined = reader.ReadBoolean();
		_useScriptHandler = reader.ReadBoolean();
		_upgradeXsl = reader.ReadStringOrNull();
		_minVersionToUpgrade = reader.ReadStringOrNull();
		_maxVersionToUpgrade = reader.ReadStringOrNull();
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}
}
