using System;
using System.Collections;
using System.Xml;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class CellSet
{
	internal const int FilterAxisOrdinal = -1;

	private MDDatasetFormatter datasetFormatter;

	private AxisCollection axes;

	private CellCollection cells;

	private AdomdConnection connection;

	private Axis filterAxis;

	private string cubeName;

	private OlapInfo olapInfo;

	internal MDDatasetFormatter Formatter => datasetFormatter;

	public AxisCollection Axes
	{
		get
		{
			if (axes == null)
			{
				axes = new AxisCollection(connection, this, cubeName);
			}
			return axes;
		}
	}

	public Axis FilterAxis
	{
		get
		{
			if (null == filterAxis && datasetFormatter.FilterAxis != null)
			{
				filterAxis = new Axis(connection, datasetFormatter.FilterAxis, cubeName, this, -1);
			}
			return filterAxis;
		}
	}

	public CellCollection Cells
	{
		get
		{
			if (cells == null)
			{
				cells = new CellCollection(this);
			}
			return cells;
		}
	}

	public Cell this[int index] => Cells[index];

	public Cell this[int index1, int index2] => Cells[index1, index2];

	public Cell this[params int[] indexes] => Cells[indexes];

	public Cell this[ICollection indexes] => Cells[indexes];

	public OlapInfo OlapInfo
	{
		get
		{
			if (olapInfo == null)
			{
				olapInfo = new OlapInfo(Formatter);
			}
			return olapInfo;
		}
	}

	internal CellSet(MDDatasetFormatter formatter)
		: this(null, formatter)
	{
	}

	internal CellSet(AdomdConnection connection, MDDatasetFormatter formatter)
	{
		datasetFormatter = formatter;
		this.connection = connection;
		cubeName = formatter.CubeName;
	}

	public static CellSet LoadXml(XmlReader xmlTextReader)
	{
		if (xmlTextReader == null)
		{
			throw new ArgumentNullException("xmlTextReader");
		}
		if (xmlTextReader.ReadState != ReadState.Initial && xmlTextReader.ReadState != ReadState.Interactive)
		{
			throw new ArgumentException(SR.CellSet_InvalidStateOfReader(xmlTextReader.ReadState.ToString()), "xmlTextReader");
		}
		try
		{
			MDDatasetFormatter mDDatasetFormatter = null;
			XmlReader xmlReader = null;
			if (xmlTextReader is XmlaReader)
			{
				((XmlaReader)xmlTextReader).SkipElements = true;
				xmlReader = xmlTextReader;
			}
			else
			{
				xmlReader = new SkippingWrapperReader(xmlTextReader);
			}
			mDDatasetFormatter = SoapFormatter.ReadDataSetResponse(xmlReader);
			return new CellSet(mDDatasetFormatter);
		}
		catch (XmlaException innerException)
		{
			throw new AdomdErrorResponseException(innerException);
		}
		catch (XmlException innerException2)
		{
			throw new AdomdUnknownResponseException(XmlaSR.UnknownServerResponseFormat, innerException2);
		}
	}
}
