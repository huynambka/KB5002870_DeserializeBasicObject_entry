using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.AnalysisServices.BackEnd;

public abstract class DMMeasureCollectionWriter : DMMeasureCollectionReaderWriter, IWriter<ICollection<DataModelingMeasure>, DataModelingMeasure>
{
	internal const string DefaultCommandText = "CALCULATE; \r\nCREATE MEMBER CURRENTCUBE.Measures.[__No measures defined] AS 1; \r\nALTER CUBE CURRENTCUBE UPDATE DIMENSION Measures, Default_Member = [__No measures defined]; ";

	public bool IsUpgrading { get; set; }

	public virtual void WriteToServer(ICollection<DataModelingMeasure> objectCollection, DataModelingSandbox sandbox)
	{
		if (IsUpgrading)
		{
			foreach (DataModelingMeasure item in objectCollection)
			{
				item.UpdateSupportMeasures();
			}
		}
		DataModelingSandboxAmo dataModelingSandboxAmo = (DataModelingSandboxAmo)sandbox.Impl;
		MajorObject serverObject = WriteServerObjects(objectCollection, dataModelingSandboxAmo);
		dataModelingSandboxAmo.UpdateServerObject(serverObject, (UpdateOptions)1);
	}

	protected abstract MajorObject WriteServerObjects(ICollection<DataModelingMeasure> measureCollection, DataModelingSandboxAmo sandbox);

	protected static string BracketMeasureName(string measureName)
	{
		return string.Format(CultureInfo.InvariantCulture, "[{0}]", SandboxNameValidators.EscapeCharacters(measureName, ']'));
	}
}
