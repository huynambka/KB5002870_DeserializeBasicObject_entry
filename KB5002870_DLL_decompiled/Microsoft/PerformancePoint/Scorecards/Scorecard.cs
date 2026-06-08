using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Scorecard : FirstClassElement, IParameterPoint, ICloneable, IDiffable, IEquatable<Scorecard>, IWebPluggableView
{
	private ConfiguredViewCollection configuredViews = new ConfiguredViewCollection();

	private readonly EndPointCollection endPoints = new EndPointCollection();

	private readonly ParameterDefinitionCollection beginPoints = new ParameterDefinitionCollection();

	[XmlIgnore]
	public ConfiguredView ConfiguredView
	{
		get
		{
			if (configuredViews != null && configuredViews.Count > 0)
			{
				return configuredViews[0];
			}
			return null;
		}
		set
		{
			if (configuredViews != null)
			{
				if (configuredViews.Count > 0)
				{
					configuredViews[0] = value;
				}
				else
				{
					configuredViews.Add(value);
				}
			}
		}
	}

	[XmlArray]
	public ConfiguredViewCollection ConfiguredViews => configuredViews;

	[XmlArray]
	public EndPointCollection EndPoints => endPoints;

	[XmlArray]
	public ParameterDefinitionCollection BeginPoints => beginPoints;

	[XmlAttribute]
	public virtual string RendererClassName
	{
		get
		{
			return GetRendererClassForNativeFCO();
		}
		set
		{
		}
	}

	public Scorecard()
	{
		base.ContentType = FCOContentType.PpsScorecard;
	}

	public static Scorecard CreateNew()
	{
		return new Scorecard();
	}

	public static string GetRendererClassForNativeFCO()
	{
		AssemblyName name = typeof(ReportView).Assembly.GetName();
		string text = name.Version.ToString();
		StringBuilder stringBuilder = new StringBuilder();
		byte[] publicKeyToken = name.GetPublicKeyToken();
		byte[] array = publicKeyToken;
		foreach (byte b in array)
		{
			stringBuilder.Append(b.ToString("x2", CultureInfo.InvariantCulture));
		}
		return string.Format(CultureInfo.InvariantCulture, "Microsoft.PerformancePoint.Scorecards.ServerRendering.ScorecardCtrl, Microsoft.PerformancePoint.Scorecards.ServerRendering, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[2]
		{
			text,
			stringBuilder.ToString()
		});
	}

	public override object Clone()
	{
		Scorecard scorecard = new Scorecard();
		scorecard.CopyFrom(this);
		return scorecard;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is Scorecard scorecard)
		{
			configuredViews = (ConfiguredViewCollection)scorecard.configuredViews.Clone();
			EndPoints.Clear();
			EndPoints.AddRange(scorecard.EndPoints.Clone() as EndPointCollection);
			BeginPoints.Clear();
			BeginPoints.AddRange(scorecard.BeginPoints.Clone() as ParameterDefinitionCollection);
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is Scorecard scorecard))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		DiffTheConfiguredViews(diffCollection, oldValue);
		if (BeginPoints != null && scorecard.BeginPoints != null)
		{
			diffCollection.AddRange(BeginPoints.Diff(scorecard.BeginPoints));
		}
		if (EndPoints != null && scorecard.EndPoints != null)
		{
			diffCollection.AddRange(EndPoints.Diff(scorecard.EndPoints));
		}
		return diffCollection;
	}

	private void DiffTheConfiguredViews(DiffCollection diffs, object oldValue)
	{
		Hashtable hashtable = new Hashtable();
		foreach (ConfiguredView configuredView3 in configuredViews)
		{
			int num = ((Scorecard)oldValue).configuredViews.IndexOfGuid(configuredView3.Guid);
			if (num != -1)
			{
				ConfiguredView oldValue2 = ((Scorecard)oldValue).configuredViews[num];
				DiffCollection diffCollection = configuredView3.Diff(oldValue2);
				if (diffCollection.Count > 0)
				{
					diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ConfiguredViewCollection_FieldChangedFormat"), new object[1] { configuredView3.Name.Text }), ClientResources.GetString("ConfiguredViewCollection_FieldChangedValue"), ClientResources.GetString("ConfiguredViewCollection_FieldChangedValue")));
				}
			}
			else
			{
				diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ConfiguredViewCollection_FieldChangedFormat"), new object[1] { configuredView3.Name.Text }), ClientResources.GetString("OldValueMissing"), ClientResources.GetString("ConfiguredViewCollection_FieldChangedValue")));
			}
			hashtable.Add(configuredView3.Guid, configuredView3.Guid);
		}
		foreach (ConfiguredView configuredView4 in ((Scorecard)oldValue).configuredViews)
		{
			object obj = hashtable[configuredView4.Guid];
			if (obj == null)
			{
				diffs.Add(new Diff(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ConfiguredViewCollection_FieldChangedFormat"), new object[1] { configuredView4.Name.Text }), ClientResources.GetString("ConfiguredViewCollection_FieldChangedValue"), ClientResources.GetString("NewValueMissing")));
			}
		}
	}

	private void ValidateCommon()
	{
		base.Validate();
	}

	public override void Validate()
	{
		ValidateCommon();
		foreach (ConfiguredView configuredView in configuredViews)
		{
			configuredView.Validate();
		}
	}

	public void CrossValidate()
	{
		ValidateCommon();
		foreach (ConfiguredView configuredView in configuredViews)
		{
			configuredView.Validate();
		}
	}

	public override List<RepositoryLocation> GetChildFCOLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		list.AddRange(GetKpiLocations());
		list.AddRange(GetIndicatorLocations());
		foreach (ConfiguredView configuredView in ConfiguredViews)
		{
			RepositoryLocation dataSourceLocation = configuredView.DataSourceLocation;
			if (!list.Contains(dataSourceLocation) && !dataSourceLocation.IsFixedValuesDataSource())
			{
				list.Add(dataSourceLocation);
			}
		}
		return list;
	}

	public List<RepositoryLocation> GetKpiLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (ConfiguredView configuredView in ConfiguredViews)
		{
			List<RepositoryLocation> kpiLocations = configuredView.GetKpiLocations();
			if (list.Count == 0)
			{
				list.AddRange(kpiLocations);
				continue;
			}
			foreach (RepositoryLocation item in kpiLocations)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public List<RepositoryLocation> GetIndicatorLocations()
	{
		List<RepositoryLocation> list = new List<RepositoryLocation>();
		foreach (ConfiguredView configuredView in ConfiguredViews)
		{
			List<RepositoryLocation> indicatorLocations = configuredView.GetIndicatorLocations();
			if (list.Count == 0)
			{
				list.AddRange(indicatorLocations);
				continue;
			}
			foreach (RepositoryLocation item in indicatorLocations)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void InitBeginPoints()
	{
		beginPoints.Clear();
		ParameterDefinition parameterDefinition = new ParameterDefinition();
		parameterDefinition.DisplayName = ClientResources.GetString("BeginPoint_Kpi");
		parameterDefinition.CustomDefinition = Constants.BeginPoint_Kpi;
		parameterDefinition.ParameterProviderId = "ParameterScorecardKpiProvider";
		parameterDefinition.ParameterUniqueName = Guid.NewGuid().ToString();
		parameterDefinition.EmitterType = BeginPointEmitterType.BothAConditionalVisibilityAndParameterEmitter;
		beginPoints.Add(parameterDefinition);
		parameterDefinition = new ParameterDefinition();
		parameterDefinition.DisplayName = ClientResources.GetString("BeginPoint_ScorecardCell");
		parameterDefinition.CustomDefinition = Constants.BeginPoint_ScorecardCell;
		parameterDefinition.ParameterProviderId = "ParameterScorecardCellProvider";
		parameterDefinition.ParameterUniqueName = Guid.NewGuid().ToString();
		parameterDefinition.EmitterType = BeginPointEmitterType.ParameterEmitter;
		beginPoints.Add(parameterDefinition);
		parameterDefinition = new ParameterDefinition();
		parameterDefinition.DisplayName = ClientResources.GetString("BeginPoint_ScorecardRowMember");
		parameterDefinition.CustomDefinition = Constants.BeginPoint_ScorecardRowMember;
		parameterDefinition.ParameterProviderId = "ParameterScorecardRowMemberProvider";
		parameterDefinition.ParameterUniqueName = Guid.NewGuid().ToString();
		parameterDefinition.EmitterType = BeginPointEmitterType.ParameterEmitter;
		beginPoints.Add(parameterDefinition);
		parameterDefinition = new ParameterDefinition();
		parameterDefinition.DisplayName = ClientResources.GetString("BeginPoint_ScorecardColumnMember");
		parameterDefinition.CustomDefinition = Constants.BeginPoint_ScorecardColumnMember;
		parameterDefinition.ParameterProviderId = "ParameterScorecardColumnMemberProvider";
		parameterDefinition.ParameterUniqueName = Guid.NewGuid().ToString();
		parameterDefinition.EmitterType = BeginPointEmitterType.ParameterEmitter;
		beginPoints.Add(parameterDefinition);
	}

	public void InitEndPoints()
	{
		endPoints.Clear();
		endPoints.Add(new EndPoint(Constants.EndPoint_Page, ClientResources.GetString("EndPoint_Page"), acceptsMultipleFilterLinks: true));
		endPoints.Add(new EndPoint(Constants.EndPoint_Row, ClientResources.GetString("EndPoint_Row")));
		endPoints.Add(new EndPoint(Constants.EndPoint_Column, ClientResources.GetString("EndPoint_Column")));
		endPoints.Add(new EndPoint(Constants.EndPoint_TIFormula, ClientResources.GetString("EndPoint_TIFormula"), acceptsMultipleFilterLinks: true));
		endPoints.Add(new EndPoint(Constants.EndPoint_TICurrentDateTime.ToString(), ClientResources.GetString("EndPoint_TICurrentDateTime"), acceptsMultipleFilterLinks: true));
		foreach (EndPoint endPoint in endPoints)
		{
			endPoint.Category = EndPointCategory.Axis;
		}
	}

	public bool Equals(Scorecard other)
	{
		if (other != null)
		{
			return Equals((FirstClassElement)other);
		}
		return false;
	}
}
