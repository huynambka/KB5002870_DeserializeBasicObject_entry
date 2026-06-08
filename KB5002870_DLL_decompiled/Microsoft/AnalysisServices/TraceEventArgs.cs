using System;
using System.Runtime.InteropServices;
using System.Xml;
using Microsoft.AnalysisServices.Core;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices;

[Guid("9324A406-7388-49a1-BA4A-8A6D4D9DD98C")]
public sealed class TraceEventArgs : EventArgs
{
	private string[] data = new string[Trace.TraceColumnCount];

	internal XmlaMessageCollection xmlaMessages;

	public string this[TraceColumn column]
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return data[column];
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			data[column] = value;
		}
	}

	public XmlaMessageCollection XmlaMessages => xmlaMessages;

	public TraceEventClass EventClass
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			string text = data[0];
			if (text == null)
			{
				return (TraceEventClass)0;
			}
			return (TraceEventClass)Enum.Parse(typeof(TraceEventClass), text);
		}
	}

	public TraceEventSubclass EventSubclass
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			string text = data[0];
			string text2 = data[1];
			if (text == null || text2 == null)
			{
				return (TraceEventSubclass)0;
			}
			return GetEventSubclass(XmlConvert.ToInt32(text), XmlConvert.ToInt32(text2));
		}
	}

	public DateTime CurrentTime => XmlConvert.ToDateTime(this[(TraceColumn)2], XmlDateTimeSerializationMode.Utc).ToLocalTime();

	public DateTime StartTime => XmlConvert.ToDateTime(this[(TraceColumn)3], XmlDateTimeSerializationMode.Utc).ToLocalTime();

	public DateTime EndTime => XmlConvert.ToDateTime(this[(TraceColumn)4], XmlDateTimeSerializationMode.Utc).ToLocalTime();

	public long Duration => XmlConvert.ToInt64(this[(TraceColumn)5]);

	public long CpuTime => XmlConvert.ToInt64(this[(TraceColumn)6]);

	public string JobID => data[7];

	public string SessionType => data[8];

	public long ProgressTotal => XmlConvert.ToInt64(this[(TraceColumn)9]);

	public long IntegerData => XmlConvert.ToInt64(this[(TraceColumn)10]);

	public string ObjectID => data[11];

	public Type ObjectType
	{
		get
		{
			string text = data[12];
			if (text == null)
			{
				return null;
			}
			return XmlConvert.ToInt32(text) switch
			{
				100000 => typeof(Server), 
				100001 => typeof(Command), 
				100002 => typeof(Database), 
				100003 => typeof(DataSource), 
				100004 => typeof(DatabasePermission), 
				100005 => typeof(Role), 
				100006 => typeof(Dimension), 
				100007 => typeof(DimensionAttribute), 
				100008 => typeof(Hierarchy), 
				100009 => typeof(Level), 
				100010 => typeof(Cube), 
				100011 => typeof(CubePermission), 
				100012 => typeof(CubeDimension), 
				100013 => typeof(CubeAttribute), 
				100014 => typeof(CubeHierarchy), 
				100016 => typeof(MeasureGroup), 
				100017 => typeof(MeasureGroupDimension), 
				100018 => typeof(MeasureGroupAttribute), 
				100020 => typeof(Measure), 
				100021 => typeof(Partition), 
				100025 => typeof(AggregationDesign), 
				100026 => typeof(AggregationDesignDimension), 
				100027 => typeof(AggregationDesignAttribute), 
				100028 => typeof(Aggregation), 
				100029 => typeof(AggregationDimension), 
				100030 => typeof(AggregationAttribute), 
				100032 => typeof(MiningStructure), 
				100033 => typeof(MiningStructureColumn), 
				100037 => typeof(MiningModel), 
				100038 => typeof(MiningModelColumn), 
				100039 => typeof(AlgorithmParameter), 
				100041 => typeof(MiningModelPermission), 
				100042 => typeof(DimensionPermission), 
				100043 => typeof(MiningStructurePermission), 
				100044 => typeof(Assembly), 
				100045 => typeof(Assembly), 
				100046 => typeof(Role), 
				100047 => typeof(AttributePermission), 
				100048 => typeof(AttributePermission), 
				100049 => typeof(CellPermission), 
				100050 => typeof(CubeDimensionPermission), 
				100051 => typeof(Trace), 
				100052 => typeof(Kpi), 
				100053 => typeof(DataSourceView), 
				100054 => typeof(Perspective), 
				100100 => typeof(CommandCollection), 
				100101 => typeof(DatabaseCollection), 
				100102 => typeof(DataSourceCollection), 
				100103 => typeof(DatabasePermission), 
				100104 => typeof(RoleCollection), 
				100105 => typeof(DimensionCollection), 
				100106 => typeof(DimensionAttributeCollection), 
				100107 => typeof(HierarchyCollection), 
				100108 => typeof(LevelCollection), 
				100109 => typeof(CubeCollection), 
				100110 => typeof(CubePermissionCollection), 
				100111 => typeof(CubeDimensionCollection), 
				100112 => typeof(CubeAttributeCollection), 
				100113 => typeof(CubeHierarchyCollection), 
				100115 => typeof(MeasureGroupCollection), 
				100116 => typeof(MeasureGroupDimensionCollection), 
				100117 => typeof(MeasureGroupAttributeCollection), 
				100119 => typeof(MeasureCollection), 
				100120 => typeof(PartitionCollection), 
				100124 => typeof(AggregationDesignCollection), 
				100125 => typeof(AggregationDesignDimensionCollection), 
				100126 => typeof(AggregationDesignAttributeCollection), 
				100127 => typeof(AggregationCollection), 
				100128 => typeof(AggregationDimensionCollection), 
				100129 => typeof(AggregationAttributeCollection), 
				100131 => typeof(MiningStructureCollection), 
				100132 => typeof(MiningStructureColumnCollection), 
				100136 => typeof(MiningModelCollection), 
				100137 => typeof(MiningModelColumnCollection), 
				100138 => typeof(AlgorithmParameterCollection), 
				100140 => typeof(MiningModelPermissionCollection), 
				100141 => typeof(DimensionPermissionCollection), 
				100142 => typeof(MiningStructurePermissionCollection), 
				100143 => typeof(AssemblyCollection), 
				100144 => typeof(AssemblyCollection), 
				100145 => typeof(RoleCollection), 
				100146 => typeof(AttributePermissionCollection), 
				100147 => typeof(AttributePermissionCollection), 
				100148 => typeof(CellPermissionCollection), 
				100149 => typeof(CubeDimensionPermissionCollection), 
				100150 => typeof(TraceCollection), 
				100151 => typeof(KpiCollection), 
				100152 => typeof(DataSourceViewCollection), 
				100153 => typeof(PerspectiveCollection), 
				801002 => typeof(Database), 
				802010 => typeof(Model), 
				802011 => typeof(DataSource), 
				802012 => typeof(Table), 
				802013 => typeof(Column), 
				802014 => typeof(AttributeHierarchy), 
				802015 => typeof(Partition), 
				802016 => typeof(Relationship), 
				802017 => typeof(Measure), 
				802018 => typeof(Hierarchy), 
				802019 => typeof(Level), 
				802020 => typeof(Annotation), 
				802021 => typeof(KPI), 
				802022 => typeof(Culture), 
				802023 => typeof(ObjectTranslation), 
				802024 => typeof(LinguisticMetadata), 
				802038 => typeof(Perspective), 
				802039 => typeof(PerspectiveTable), 
				802040 => typeof(PerspectiveColumn), 
				802041 => typeof(PerspectiveHierarchy), 
				802042 => typeof(PerspectiveMeasure), 
				802043 => typeof(ModelRole), 
				802044 => typeof(ModelRoleMember), 
				802045 => typeof(TablePermission), 
				_ => null, 
			};
		}
	}

	public string ObjectName => data[13];

	public string ObjectPath => data[14];

	public string ObjectReference => this[(TraceColumn)15];

	public string SessionID => data[39];

	public int Severity => XmlConvert.ToInt32(this[(TraceColumn)22]);

	public TraceEventSuccess Success => (TraceEventSuccess)(Utils.Trim(data[23]) switch
	{
		null => -1, 
		"0" => 0, 
		"1" => 1, 
		_ => 2, 
	});

	public string Error => data[24];

	public string ConnectionID => data[25];

	public string DatabaseName => data[28];

	public string NTUserName => data[32];

	public string NTDomainName => data[33];

	public string ClientHostName => data[35];

	public string ClientProcessID => data[36];

	public string ApplicationName => data[37];

	public string NTCanonicalUserName => data[40];

	public string Spid => data[41];

	public string TextData => data[42];

	public string ServerName => data[43];

	public string RequestParameters => data[44];

	public string RequestProperties => data[45];

	private TraceEventSubclass GetEventSubclass(int eventClass, int eventSubclass)
	{
		switch (eventClass)
		{
		case 4:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)1;
			case 2:
				return (TraceEventSubclass)2;
			case 3:
				return (TraceEventSubclass)3;
			case 4:
				return (TraceEventSubclass)4;
			}
			break;
		case 19:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)5;
			case 2:
				return (TraceEventSubclass)6;
			case 3:
				return (TraceEventSubclass)7;
			case 4:
				return (TraceEventSubclass)159;
			case 5:
				return (TraceEventSubclass)160;
			case 6:
				return (TraceEventSubclass)173;
			case 7:
				return (TraceEventSubclass)174;
			}
			break;
		case 5:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)8;
			case 2:
				return (TraceEventSubclass)9;
			case 3:
				return (TraceEventSubclass)10;
			case 4:
				return (TraceEventSubclass)11;
			case 5:
				return (TraceEventSubclass)12;
			case 6:
				return (TraceEventSubclass)13;
			case 7:
				return (TraceEventSubclass)14;
			case 8:
				return (TraceEventSubclass)15;
			case 9:
				return (TraceEventSubclass)16;
			case 10:
				return (TraceEventSubclass)17;
			case 11:
				return (TraceEventSubclass)18;
			case 12:
				return (TraceEventSubclass)19;
			case 13:
				return (TraceEventSubclass)20;
			case 14:
				return (TraceEventSubclass)21;
			case 15:
				return (TraceEventSubclass)22;
			case 16:
				return (TraceEventSubclass)23;
			case 17:
				return (TraceEventSubclass)24;
			case 18:
				return (TraceEventSubclass)25;
			case 19:
				return (TraceEventSubclass)26;
			case 20:
				return (TraceEventSubclass)27;
			case 21:
				return (TraceEventSubclass)28;
			case 22:
				return (TraceEventSubclass)29;
			case 23:
				return (TraceEventSubclass)30;
			case 24:
				return (TraceEventSubclass)31;
			case 25:
				return (TraceEventSubclass)32;
			case 26:
				return (TraceEventSubclass)33;
			case 27:
				return (TraceEventSubclass)34;
			case 28:
				return (TraceEventSubclass)35;
			case 29:
				return (TraceEventSubclass)36;
			case 30:
				return (TraceEventSubclass)37;
			case 31:
				return (TraceEventSubclass)38;
			case 32:
				return (TraceEventSubclass)39;
			case 33:
				return (TraceEventSubclass)40;
			case 34:
				return (TraceEventSubclass)41;
			case 35:
				return (TraceEventSubclass)42;
			case 36:
				return (TraceEventSubclass)43;
			case 37:
				return (TraceEventSubclass)5;
			case 38:
				return (TraceEventSubclass)6;
			case 39:
				return (TraceEventSubclass)7;
			case 40:
				return (TraceEventSubclass)44;
			case 41:
				return (TraceEventSubclass)159;
			case 42:
				return (TraceEventSubclass)160;
			case 43:
				return (TraceEventSubclass)161;
			case 44:
				return (TraceEventSubclass)162;
			case 45:
				return (TraceEventSubclass)163;
			case 46:
				return (TraceEventSubclass)164;
			case 47:
				return (TraceEventSubclass)165;
			case 48:
				return (TraceEventSubclass)167;
			case 49:
				return (TraceEventSubclass)168;
			case 50:
				return (TraceEventSubclass)169;
			case 51:
				return (TraceEventSubclass)170;
			case 52:
				return (TraceEventSubclass)171;
			case 53:
				return (TraceEventSubclass)178;
			case 54:
				return (TraceEventSubclass)179;
			case 55:
				return (TraceEventSubclass)182;
			case 57:
				return (TraceEventSubclass)237;
			case 58:
				return (TraceEventSubclass)236;
			case 59:
				return (TraceEventSubclass)232;
			case 60:
				return (TraceEventSubclass)238;
			case 61:
				return (TraceEventSubclass)272;
			case 63:
				return (TraceEventSubclass)234;
			case 64:
				return (TraceEventSubclass)273;
			case 65:
				return (TraceEventSubclass)274;
			}
			break;
		case 6:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)8;
			case 2:
				return (TraceEventSubclass)9;
			case 3:
				return (TraceEventSubclass)10;
			case 4:
				return (TraceEventSubclass)11;
			case 5:
				return (TraceEventSubclass)12;
			case 6:
				return (TraceEventSubclass)13;
			case 7:
				return (TraceEventSubclass)14;
			case 8:
				return (TraceEventSubclass)15;
			case 9:
				return (TraceEventSubclass)16;
			case 10:
				return (TraceEventSubclass)17;
			case 11:
				return (TraceEventSubclass)18;
			case 12:
				return (TraceEventSubclass)19;
			case 13:
				return (TraceEventSubclass)20;
			case 14:
				return (TraceEventSubclass)21;
			case 15:
				return (TraceEventSubclass)22;
			case 16:
				return (TraceEventSubclass)23;
			case 17:
				return (TraceEventSubclass)24;
			case 18:
				return (TraceEventSubclass)25;
			case 19:
				return (TraceEventSubclass)26;
			case 20:
				return (TraceEventSubclass)27;
			case 21:
				return (TraceEventSubclass)28;
			case 22:
				return (TraceEventSubclass)29;
			case 23:
				return (TraceEventSubclass)30;
			case 24:
				return (TraceEventSubclass)31;
			case 25:
				return (TraceEventSubclass)32;
			case 26:
				return (TraceEventSubclass)33;
			case 27:
				return (TraceEventSubclass)34;
			case 28:
				return (TraceEventSubclass)35;
			case 29:
				return (TraceEventSubclass)36;
			case 30:
				return (TraceEventSubclass)37;
			case 31:
				return (TraceEventSubclass)38;
			case 32:
				return (TraceEventSubclass)39;
			case 33:
				return (TraceEventSubclass)40;
			case 34:
				return (TraceEventSubclass)41;
			case 35:
				return (TraceEventSubclass)42;
			case 36:
				return (TraceEventSubclass)43;
			case 37:
				return (TraceEventSubclass)5;
			case 38:
				return (TraceEventSubclass)6;
			case 39:
				return (TraceEventSubclass)7;
			case 40:
				return (TraceEventSubclass)44;
			case 41:
				return (TraceEventSubclass)159;
			case 42:
				return (TraceEventSubclass)160;
			case 43:
				return (TraceEventSubclass)161;
			case 44:
				return (TraceEventSubclass)162;
			case 45:
				return (TraceEventSubclass)163;
			case 46:
				return (TraceEventSubclass)164;
			case 47:
				return (TraceEventSubclass)165;
			case 48:
				return (TraceEventSubclass)167;
			case 49:
				return (TraceEventSubclass)168;
			case 50:
				return (TraceEventSubclass)169;
			case 51:
				return (TraceEventSubclass)170;
			case 52:
				return (TraceEventSubclass)171;
			case 53:
				return (TraceEventSubclass)178;
			case 54:
				return (TraceEventSubclass)179;
			case 55:
				return (TraceEventSubclass)182;
			case 57:
				return (TraceEventSubclass)237;
			case 58:
				return (TraceEventSubclass)236;
			case 59:
				return (TraceEventSubclass)232;
			case 60:
				return (TraceEventSubclass)238;
			case 61:
				return (TraceEventSubclass)272;
			case 63:
				return (TraceEventSubclass)234;
			case 64:
				return (TraceEventSubclass)273;
			case 65:
				return (TraceEventSubclass)274;
			}
			break;
		case 7:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)8;
			case 2:
				return (TraceEventSubclass)9;
			case 3:
				return (TraceEventSubclass)10;
			case 4:
				return (TraceEventSubclass)11;
			case 5:
				return (TraceEventSubclass)12;
			case 6:
				return (TraceEventSubclass)13;
			case 7:
				return (TraceEventSubclass)14;
			case 8:
				return (TraceEventSubclass)15;
			case 9:
				return (TraceEventSubclass)16;
			case 10:
				return (TraceEventSubclass)17;
			case 11:
				return (TraceEventSubclass)18;
			case 12:
				return (TraceEventSubclass)19;
			case 13:
				return (TraceEventSubclass)20;
			case 14:
				return (TraceEventSubclass)21;
			case 15:
				return (TraceEventSubclass)22;
			case 16:
				return (TraceEventSubclass)23;
			case 17:
				return (TraceEventSubclass)24;
			case 18:
				return (TraceEventSubclass)25;
			case 19:
				return (TraceEventSubclass)26;
			case 20:
				return (TraceEventSubclass)27;
			case 21:
				return (TraceEventSubclass)28;
			case 22:
				return (TraceEventSubclass)29;
			case 23:
				return (TraceEventSubclass)30;
			case 24:
				return (TraceEventSubclass)31;
			case 25:
				return (TraceEventSubclass)32;
			case 26:
				return (TraceEventSubclass)33;
			case 27:
				return (TraceEventSubclass)34;
			case 28:
				return (TraceEventSubclass)35;
			case 29:
				return (TraceEventSubclass)36;
			case 30:
				return (TraceEventSubclass)37;
			case 31:
				return (TraceEventSubclass)38;
			case 32:
				return (TraceEventSubclass)39;
			case 33:
				return (TraceEventSubclass)40;
			case 34:
				return (TraceEventSubclass)41;
			case 35:
				return (TraceEventSubclass)42;
			case 36:
				return (TraceEventSubclass)43;
			case 37:
				return (TraceEventSubclass)5;
			case 38:
				return (TraceEventSubclass)6;
			case 39:
				return (TraceEventSubclass)7;
			case 40:
				return (TraceEventSubclass)44;
			case 41:
				return (TraceEventSubclass)159;
			case 42:
				return (TraceEventSubclass)160;
			case 43:
				return (TraceEventSubclass)161;
			case 44:
				return (TraceEventSubclass)162;
			case 45:
				return (TraceEventSubclass)163;
			case 46:
				return (TraceEventSubclass)164;
			case 47:
				return (TraceEventSubclass)165;
			case 48:
				return (TraceEventSubclass)167;
			case 49:
				return (TraceEventSubclass)168;
			case 50:
				return (TraceEventSubclass)169;
			case 51:
				return (TraceEventSubclass)170;
			case 52:
				return (TraceEventSubclass)171;
			case 53:
				return (TraceEventSubclass)178;
			case 54:
				return (TraceEventSubclass)179;
			case 55:
				return (TraceEventSubclass)182;
			case 57:
				return (TraceEventSubclass)237;
			case 58:
				return (TraceEventSubclass)236;
			case 59:
				return (TraceEventSubclass)232;
			case 60:
				return (TraceEventSubclass)238;
			case 61:
				return (TraceEventSubclass)272;
			case 63:
				return (TraceEventSubclass)234;
			case 64:
				return (TraceEventSubclass)273;
			case 65:
				return (TraceEventSubclass)274;
			}
			break;
		case 8:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)8;
			case 2:
				return (TraceEventSubclass)9;
			case 3:
				return (TraceEventSubclass)10;
			case 4:
				return (TraceEventSubclass)11;
			case 5:
				return (TraceEventSubclass)12;
			case 6:
				return (TraceEventSubclass)13;
			case 7:
				return (TraceEventSubclass)14;
			case 8:
				return (TraceEventSubclass)15;
			case 9:
				return (TraceEventSubclass)16;
			case 10:
				return (TraceEventSubclass)17;
			case 11:
				return (TraceEventSubclass)18;
			case 12:
				return (TraceEventSubclass)19;
			case 13:
				return (TraceEventSubclass)20;
			case 14:
				return (TraceEventSubclass)21;
			case 15:
				return (TraceEventSubclass)22;
			case 16:
				return (TraceEventSubclass)23;
			case 17:
				return (TraceEventSubclass)24;
			case 18:
				return (TraceEventSubclass)25;
			case 19:
				return (TraceEventSubclass)26;
			case 20:
				return (TraceEventSubclass)27;
			case 21:
				return (TraceEventSubclass)28;
			case 22:
				return (TraceEventSubclass)29;
			case 23:
				return (TraceEventSubclass)30;
			case 24:
				return (TraceEventSubclass)31;
			case 25:
				return (TraceEventSubclass)32;
			case 26:
				return (TraceEventSubclass)33;
			case 27:
				return (TraceEventSubclass)34;
			case 28:
				return (TraceEventSubclass)35;
			case 29:
				return (TraceEventSubclass)36;
			case 30:
				return (TraceEventSubclass)37;
			case 31:
				return (TraceEventSubclass)38;
			case 32:
				return (TraceEventSubclass)39;
			case 33:
				return (TraceEventSubclass)40;
			case 34:
				return (TraceEventSubclass)41;
			case 35:
				return (TraceEventSubclass)42;
			case 36:
				return (TraceEventSubclass)43;
			case 37:
				return (TraceEventSubclass)5;
			case 38:
				return (TraceEventSubclass)6;
			case 39:
				return (TraceEventSubclass)7;
			case 40:
				return (TraceEventSubclass)44;
			case 41:
				return (TraceEventSubclass)159;
			case 42:
				return (TraceEventSubclass)160;
			case 43:
				return (TraceEventSubclass)161;
			case 44:
				return (TraceEventSubclass)162;
			case 45:
				return (TraceEventSubclass)163;
			case 46:
				return (TraceEventSubclass)164;
			case 47:
				return (TraceEventSubclass)165;
			case 48:
				return (TraceEventSubclass)167;
			case 49:
				return (TraceEventSubclass)168;
			case 50:
				return (TraceEventSubclass)169;
			case 51:
				return (TraceEventSubclass)170;
			case 52:
				return (TraceEventSubclass)171;
			case 53:
				return (TraceEventSubclass)178;
			case 54:
				return (TraceEventSubclass)179;
			case 55:
				return (TraceEventSubclass)182;
			case 57:
				return (TraceEventSubclass)237;
			case 58:
				return (TraceEventSubclass)236;
			case 59:
				return (TraceEventSubclass)232;
			case 60:
				return (TraceEventSubclass)238;
			case 61:
				return (TraceEventSubclass)272;
			case 63:
				return (TraceEventSubclass)234;
			case 64:
				return (TraceEventSubclass)273;
			case 65:
				return (TraceEventSubclass)274;
			}
			break;
		case 9:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)45;
			case 1:
				return (TraceEventSubclass)46;
			case 2:
				return (TraceEventSubclass)47;
			case 3:
				return (TraceEventSubclass)188;
			case 4:
				return (TraceEventSubclass)275;
			}
			break;
		case 10:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)45;
			case 1:
				return (TraceEventSubclass)46;
			case 2:
				return (TraceEventSubclass)47;
			case 3:
				return (TraceEventSubclass)188;
			case 4:
				return (TraceEventSubclass)275;
			}
			break;
		case 15:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)48;
			case 1:
				return (TraceEventSubclass)49;
			case 2:
				return (TraceEventSubclass)10;
			case 3:
				return (TraceEventSubclass)8;
			case 4:
				return (TraceEventSubclass)50;
			case 5:
				return (TraceEventSubclass)51;
			case 6:
				return (TraceEventSubclass)52;
			case 7:
				return (TraceEventSubclass)53;
			case 8:
				return (TraceEventSubclass)5;
			case 9:
				return (TraceEventSubclass)6;
			case 10:
				return (TraceEventSubclass)54;
			case 11:
				return (TraceEventSubclass)55;
			case 12:
				return (TraceEventSubclass)56;
			case 13:
				return (TraceEventSubclass)57;
			case 14:
				return (TraceEventSubclass)58;
			case 15:
				return (TraceEventSubclass)59;
			case 16:
				return (TraceEventSubclass)60;
			case 17:
				return (TraceEventSubclass)61;
			case 18:
				return (TraceEventSubclass)7;
			case 19:
				return (TraceEventSubclass)62;
			case 20:
				return (TraceEventSubclass)160;
			case 21:
				return (TraceEventSubclass)159;
			case 22:
				return (TraceEventSubclass)172;
			case 23:
				return (TraceEventSubclass)173;
			case 24:
				return (TraceEventSubclass)174;
			case 25:
				return (TraceEventSubclass)220;
			case 26:
				return (TraceEventSubclass)229;
			case 27:
				return (TraceEventSubclass)230;
			case 28:
				return (TraceEventSubclass)231;
			case 29:
				return (TraceEventSubclass)232;
			case 30:
				return (TraceEventSubclass)228;
			case 31:
				return (TraceEventSubclass)233;
			case 32:
				return (TraceEventSubclass)234;
			case 33:
				return (TraceEventSubclass)235;
			case 34:
				return (TraceEventSubclass)236;
			case 35:
				return (TraceEventSubclass)269;
			case 36:
				return (TraceEventSubclass)270;
			case 37:
				return (TraceEventSubclass)271;
			case 38:
				return (TraceEventSubclass)291;
			case 10000:
				return (TraceEventSubclass)63;
			}
			break;
		case 16:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)48;
			case 1:
				return (TraceEventSubclass)49;
			case 2:
				return (TraceEventSubclass)10;
			case 3:
				return (TraceEventSubclass)8;
			case 4:
				return (TraceEventSubclass)50;
			case 5:
				return (TraceEventSubclass)51;
			case 6:
				return (TraceEventSubclass)52;
			case 7:
				return (TraceEventSubclass)53;
			case 8:
				return (TraceEventSubclass)5;
			case 9:
				return (TraceEventSubclass)6;
			case 10:
				return (TraceEventSubclass)54;
			case 11:
				return (TraceEventSubclass)55;
			case 12:
				return (TraceEventSubclass)56;
			case 13:
				return (TraceEventSubclass)57;
			case 14:
				return (TraceEventSubclass)58;
			case 15:
				return (TraceEventSubclass)59;
			case 16:
				return (TraceEventSubclass)60;
			case 17:
				return (TraceEventSubclass)61;
			case 18:
				return (TraceEventSubclass)7;
			case 19:
				return (TraceEventSubclass)62;
			case 20:
				return (TraceEventSubclass)160;
			case 21:
				return (TraceEventSubclass)159;
			case 22:
				return (TraceEventSubclass)172;
			case 23:
				return (TraceEventSubclass)173;
			case 24:
				return (TraceEventSubclass)174;
			case 25:
				return (TraceEventSubclass)220;
			case 26:
				return (TraceEventSubclass)229;
			case 27:
				return (TraceEventSubclass)230;
			case 28:
				return (TraceEventSubclass)231;
			case 29:
				return (TraceEventSubclass)232;
			case 30:
				return (TraceEventSubclass)228;
			case 31:
				return (TraceEventSubclass)233;
			case 32:
				return (TraceEventSubclass)234;
			case 33:
				return (TraceEventSubclass)235;
			case 34:
				return (TraceEventSubclass)236;
			case 35:
				return (TraceEventSubclass)269;
			case 36:
				return (TraceEventSubclass)270;
			case 37:
				return (TraceEventSubclass)271;
			case 38:
				return (TraceEventSubclass)291;
			case 10000:
				return (TraceEventSubclass)63;
			}
			break;
		case 33:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)64;
			case 2:
				return (TraceEventSubclass)65;
			case 3:
				return (TraceEventSubclass)66;
			case 6:
				return (TraceEventSubclass)67;
			case 7:
				return (TraceEventSubclass)68;
			case 8:
				return (TraceEventSubclass)69;
			case 12:
				return (TraceEventSubclass)70;
			case 13:
				return (TraceEventSubclass)71;
			case 14:
				return (TraceEventSubclass)72;
			case 15:
				return (TraceEventSubclass)73;
			}
			break;
		case 34:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)64;
			case 2:
				return (TraceEventSubclass)65;
			case 3:
				return (TraceEventSubclass)66;
			case 6:
				return (TraceEventSubclass)67;
			case 7:
				return (TraceEventSubclass)68;
			case 8:
				return (TraceEventSubclass)69;
			case 12:
				return (TraceEventSubclass)70;
			case 13:
				return (TraceEventSubclass)71;
			case 14:
				return (TraceEventSubclass)72;
			case 15:
				return (TraceEventSubclass)73;
			case 16:
				return (TraceEventSubclass)189;
			case 17:
				return (TraceEventSubclass)190;
			case 18:
				return (TraceEventSubclass)191;
			case 19:
				return (TraceEventSubclass)192;
			}
			break;
		case 35:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)64;
			case 2:
				return (TraceEventSubclass)65;
			case 3:
				return (TraceEventSubclass)66;
			case 6:
				return (TraceEventSubclass)67;
			case 7:
				return (TraceEventSubclass)68;
			case 8:
				return (TraceEventSubclass)69;
			case 12:
				return (TraceEventSubclass)70;
			case 13:
				return (TraceEventSubclass)71;
			case 14:
				return (TraceEventSubclass)72;
			case 15:
				return (TraceEventSubclass)73;
			case 16:
				return (TraceEventSubclass)189;
			case 17:
				return (TraceEventSubclass)190;
			case 18:
				return (TraceEventSubclass)191;
			case 19:
				return (TraceEventSubclass)192;
			}
			break;
		case 36:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)74;
			case 1:
				return (TraceEventSubclass)75;
			case 2:
				return (TraceEventSubclass)76;
			case 3:
				return (TraceEventSubclass)77;
			case 4:
				return (TraceEventSubclass)78;
			case 5:
				return (TraceEventSubclass)79;
			case 6:
				return (TraceEventSubclass)80;
			case 7:
				return (TraceEventSubclass)81;
			case 8:
				return (TraceEventSubclass)82;
			case 9:
				return (TraceEventSubclass)83;
			case 10:
				return (TraceEventSubclass)84;
			case 11:
				return (TraceEventSubclass)85;
			case 12:
				return (TraceEventSubclass)86;
			case 13:
				return (TraceEventSubclass)87;
			case 14:
				return (TraceEventSubclass)88;
			case 15:
				return (TraceEventSubclass)89;
			case 16:
				return (TraceEventSubclass)90;
			case 17:
				return (TraceEventSubclass)91;
			case 18:
				return (TraceEventSubclass)92;
			case 19:
				return (TraceEventSubclass)93;
			case 20:
				return (TraceEventSubclass)94;
			case 21:
				return (TraceEventSubclass)95;
			case 22:
				return (TraceEventSubclass)96;
			case 23:
				return (TraceEventSubclass)97;
			case 24:
				return (TraceEventSubclass)98;
			case 25:
				return (TraceEventSubclass)99;
			case 26:
				return (TraceEventSubclass)100;
			case 27:
				return (TraceEventSubclass)101;
			case 28:
				return (TraceEventSubclass)102;
			case 29:
				return (TraceEventSubclass)103;
			case 30:
				return (TraceEventSubclass)104;
			case 31:
				return (TraceEventSubclass)105;
			case 32:
				return (TraceEventSubclass)106;
			case 33:
				return (TraceEventSubclass)107;
			case 34:
				return (TraceEventSubclass)108;
			case 35:
				return (TraceEventSubclass)109;
			case 36:
				return (TraceEventSubclass)110;
			case 37:
				return (TraceEventSubclass)111;
			case 38:
				return (TraceEventSubclass)112;
			case 39:
				return (TraceEventSubclass)113;
			case 40:
				return (TraceEventSubclass)114;
			case 41:
				return (TraceEventSubclass)115;
			case 42:
				return (TraceEventSubclass)116;
			case 43:
				return (TraceEventSubclass)117;
			case 44:
				return (TraceEventSubclass)166;
			case 45:
				return (TraceEventSubclass)276;
			case 46:
				return (TraceEventSubclass)277;
			case 47:
				return (TraceEventSubclass)278;
			case 48:
				return (TraceEventSubclass)279;
			case 49:
				return (TraceEventSubclass)193;
			case 50:
				return (TraceEventSubclass)194;
			case 51:
				return (TraceEventSubclass)195;
			case 52:
				return (TraceEventSubclass)196;
			case 53:
				return (TraceEventSubclass)197;
			case 54:
				return (TraceEventSubclass)198;
			case 55:
				return (TraceEventSubclass)239;
			case 56:
				return (TraceEventSubclass)241;
			case 57:
				return (TraceEventSubclass)242;
			case 58:
				return (TraceEventSubclass)243;
			case 59:
				return (TraceEventSubclass)244;
			case 60:
				return (TraceEventSubclass)245;
			case 61:
				return (TraceEventSubclass)246;
			case 62:
				return (TraceEventSubclass)247;
			case 63:
				return (TraceEventSubclass)248;
			case 64:
				return (TraceEventSubclass)249;
			case 65:
				return (TraceEventSubclass)250;
			case 67:
				return (TraceEventSubclass)251;
			case 68:
				return (TraceEventSubclass)252;
			case 69:
				return (TraceEventSubclass)253;
			case 70:
				return (TraceEventSubclass)254;
			case 71:
				return (TraceEventSubclass)255;
			case 72:
				return (TraceEventSubclass)256;
			case 73:
				return (TraceEventSubclass)257;
			case 74:
				return (TraceEventSubclass)258;
			case 75:
				return (TraceEventSubclass)259;
			case 76:
				return (TraceEventSubclass)260;
			case 77:
				return (TraceEventSubclass)240;
			case 78:
				return (TraceEventSubclass)261;
			case 79:
				return (TraceEventSubclass)262;
			case 80:
				return (TraceEventSubclass)263;
			case 81:
				return (TraceEventSubclass)264;
			case 82:
				return (TraceEventSubclass)265;
			case 83:
				return (TraceEventSubclass)266;
			case 84:
				return (TraceEventSubclass)267;
			case 85:
				return (TraceEventSubclass)268;
			case 86:
				return (TraceEventSubclass)280;
			case 87:
				return (TraceEventSubclass)281;
			case 88:
				return (TraceEventSubclass)282;
			case 89:
				return (TraceEventSubclass)283;
			case 90:
				return (TraceEventSubclass)284;
			case 91:
				return (TraceEventSubclass)285;
			case 92:
				return (TraceEventSubclass)286;
			case 93:
				return (TraceEventSubclass)287;
			case 94:
				return (TraceEventSubclass)288;
			}
			break;
		case 38:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)74;
			case 1:
				return (TraceEventSubclass)75;
			case 2:
				return (TraceEventSubclass)76;
			case 3:
				return (TraceEventSubclass)77;
			case 4:
				return (TraceEventSubclass)78;
			case 5:
				return (TraceEventSubclass)79;
			case 6:
				return (TraceEventSubclass)80;
			case 7:
				return (TraceEventSubclass)81;
			case 8:
				return (TraceEventSubclass)82;
			case 9:
				return (TraceEventSubclass)83;
			case 10:
				return (TraceEventSubclass)84;
			case 11:
				return (TraceEventSubclass)85;
			case 12:
				return (TraceEventSubclass)86;
			case 13:
				return (TraceEventSubclass)87;
			case 14:
				return (TraceEventSubclass)88;
			case 15:
				return (TraceEventSubclass)89;
			case 16:
				return (TraceEventSubclass)90;
			case 17:
				return (TraceEventSubclass)91;
			case 18:
				return (TraceEventSubclass)92;
			case 19:
				return (TraceEventSubclass)93;
			case 20:
				return (TraceEventSubclass)94;
			case 21:
				return (TraceEventSubclass)95;
			case 22:
				return (TraceEventSubclass)96;
			case 23:
				return (TraceEventSubclass)97;
			case 24:
				return (TraceEventSubclass)98;
			case 25:
				return (TraceEventSubclass)99;
			case 26:
				return (TraceEventSubclass)100;
			case 27:
				return (TraceEventSubclass)101;
			case 28:
				return (TraceEventSubclass)102;
			case 29:
				return (TraceEventSubclass)103;
			case 30:
				return (TraceEventSubclass)104;
			case 31:
				return (TraceEventSubclass)105;
			case 32:
				return (TraceEventSubclass)106;
			case 33:
				return (TraceEventSubclass)107;
			case 34:
				return (TraceEventSubclass)108;
			case 35:
				return (TraceEventSubclass)109;
			case 36:
				return (TraceEventSubclass)110;
			case 37:
				return (TraceEventSubclass)111;
			case 38:
				return (TraceEventSubclass)112;
			case 39:
				return (TraceEventSubclass)113;
			case 40:
				return (TraceEventSubclass)114;
			case 41:
				return (TraceEventSubclass)115;
			case 42:
				return (TraceEventSubclass)116;
			case 43:
				return (TraceEventSubclass)117;
			case 44:
				return (TraceEventSubclass)166;
			case 45:
				return (TraceEventSubclass)276;
			case 46:
				return (TraceEventSubclass)277;
			case 47:
				return (TraceEventSubclass)278;
			case 48:
				return (TraceEventSubclass)279;
			case 49:
				return (TraceEventSubclass)193;
			case 50:
				return (TraceEventSubclass)194;
			case 51:
				return (TraceEventSubclass)195;
			case 52:
				return (TraceEventSubclass)196;
			case 53:
				return (TraceEventSubclass)197;
			case 54:
				return (TraceEventSubclass)198;
			case 55:
				return (TraceEventSubclass)239;
			case 56:
				return (TraceEventSubclass)241;
			case 57:
				return (TraceEventSubclass)242;
			case 58:
				return (TraceEventSubclass)243;
			case 59:
				return (TraceEventSubclass)244;
			case 60:
				return (TraceEventSubclass)245;
			case 61:
				return (TraceEventSubclass)246;
			case 62:
				return (TraceEventSubclass)247;
			case 63:
				return (TraceEventSubclass)248;
			case 64:
				return (TraceEventSubclass)249;
			case 65:
				return (TraceEventSubclass)250;
			case 67:
				return (TraceEventSubclass)251;
			case 68:
				return (TraceEventSubclass)252;
			case 69:
				return (TraceEventSubclass)253;
			case 70:
				return (TraceEventSubclass)254;
			case 71:
				return (TraceEventSubclass)255;
			case 72:
				return (TraceEventSubclass)256;
			case 73:
				return (TraceEventSubclass)257;
			case 74:
				return (TraceEventSubclass)258;
			case 75:
				return (TraceEventSubclass)259;
			case 76:
				return (TraceEventSubclass)260;
			case 77:
				return (TraceEventSubclass)240;
			case 78:
				return (TraceEventSubclass)261;
			case 79:
				return (TraceEventSubclass)262;
			case 80:
				return (TraceEventSubclass)263;
			case 81:
				return (TraceEventSubclass)264;
			case 82:
				return (TraceEventSubclass)265;
			case 83:
				return (TraceEventSubclass)266;
			case 84:
				return (TraceEventSubclass)267;
			case 85:
				return (TraceEventSubclass)268;
			case 86:
				return (TraceEventSubclass)280;
			case 87:
				return (TraceEventSubclass)281;
			case 88:
				return (TraceEventSubclass)282;
			case 89:
				return (TraceEventSubclass)283;
			case 90:
				return (TraceEventSubclass)284;
			case 91:
				return (TraceEventSubclass)285;
			case 92:
				return (TraceEventSubclass)286;
			case 93:
				return (TraceEventSubclass)287;
			case 94:
				return (TraceEventSubclass)288;
			}
			break;
		case 39:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)118;
			case 1:
				return (TraceEventSubclass)119;
			case 2:
				return (TraceEventSubclass)120;
			case 3:
				return (TraceEventSubclass)121;
			case 4:
				return (TraceEventSubclass)122;
			case 5:
				return (TraceEventSubclass)123;
			case 6:
				return (TraceEventSubclass)124;
			case 7:
				return (TraceEventSubclass)125;
			case 8:
				return (TraceEventSubclass)126;
			case 9:
				return (TraceEventSubclass)127;
			case 10:
				return (TraceEventSubclass)128;
			case 11:
				return (TraceEventSubclass)129;
			case 12:
				return (TraceEventSubclass)130;
			case 13:
				return (TraceEventSubclass)131;
			case 14:
				return (TraceEventSubclass)132;
			case 15:
				return (TraceEventSubclass)133;
			case 16:
				return (TraceEventSubclass)134;
			case 17:
				return (TraceEventSubclass)135;
			case 18:
				return (TraceEventSubclass)136;
			case 19:
				return (TraceEventSubclass)137;
			case 20:
				return (TraceEventSubclass)138;
			case 21:
				return (TraceEventSubclass)139;
			case 22:
				return (TraceEventSubclass)140;
			case 23:
				return (TraceEventSubclass)141;
			case 24:
				return (TraceEventSubclass)175;
			}
			break;
		case 73:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)142;
			case 2:
				return (TraceEventSubclass)143;
			case 3:
				return (TraceEventSubclass)144;
			}
			break;
		case 76:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)145;
			case 2:
				return (TraceEventSubclass)146;
			case 3:
				return (TraceEventSubclass)147;
			case 4:
				return (TraceEventSubclass)148;
			}
			break;
		case 78:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)183;
			case 2:
				return (TraceEventSubclass)184;
			}
			break;
		case 126:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)183;
			case 2:
				return (TraceEventSubclass)184;
			}
			break;
		case 80:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)183;
			case 2:
				return (TraceEventSubclass)184;
			}
			break;
		case 81:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)149;
			case 2:
				return (TraceEventSubclass)150;
			}
			break;
		case 11:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)149;
			case 2:
				return (TraceEventSubclass)150;
			case 3:
				return (TraceEventSubclass)151;
			case 4:
				return (TraceEventSubclass)152;
			case 11:
				return (TraceEventSubclass)153;
			case 12:
				return (TraceEventSubclass)154;
			}
			break;
		case 12:
			switch (eventSubclass)
			{
			case 21:
				return (TraceEventSubclass)149;
			case 22:
				return (TraceEventSubclass)150;
			case 23:
				return (TraceEventSubclass)151;
			case 24:
				return (TraceEventSubclass)152;
			}
			break;
		case 61:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)155;
			case 2:
				return (TraceEventSubclass)156;
			case 3:
				return (TraceEventSubclass)157;
			case 4:
				return (TraceEventSubclass)158;
			}
			break;
		case 82:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)176;
			case 1:
				return (TraceEventSubclass)177;
			case 2:
				return (TraceEventSubclass)186;
			case 10:
				return (TraceEventSubclass)180;
			case 11:
				return (TraceEventSubclass)181;
			case 12:
				return (TraceEventSubclass)187;
			case 20:
				return (TraceEventSubclass)225;
			case 30:
				return (TraceEventSubclass)226;
			case 40:
				return (TraceEventSubclass)227;
			case 50:
				return (TraceEventSubclass)289;
			}
			break;
		case 83:
			switch (eventSubclass)
			{
			case 0:
				return (TraceEventSubclass)176;
			case 1:
				return (TraceEventSubclass)177;
			case 2:
				return (TraceEventSubclass)186;
			case 10:
				return (TraceEventSubclass)180;
			case 11:
				return (TraceEventSubclass)181;
			case 12:
				return (TraceEventSubclass)187;
			case 20:
				return (TraceEventSubclass)225;
			case 30:
				return (TraceEventSubclass)226;
			case 40:
				return (TraceEventSubclass)227;
			case 50:
				return (TraceEventSubclass)289;
			}
			break;
		case 85:
			if (eventSubclass == 0)
			{
				return (TraceEventSubclass)199;
			}
			break;
		case 86:
			if (eventSubclass == 0)
			{
				return (TraceEventSubclass)290;
			}
			break;
		case 110:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)200;
			case 2:
				return (TraceEventSubclass)201;
			case 3:
				return (TraceEventSubclass)202;
			case 4:
				return (TraceEventSubclass)203;
			case 5:
				return (TraceEventSubclass)204;
			case 6:
				return (TraceEventSubclass)205;
			case 7:
				return (TraceEventSubclass)206;
			case 8:
				return (TraceEventSubclass)207;
			}
			break;
		case 111:
			switch (eventSubclass)
			{
			case 100:
				return (TraceEventSubclass)208;
			case 101:
				return (TraceEventSubclass)209;
			case 102:
				return (TraceEventSubclass)210;
			case 103:
				return (TraceEventSubclass)211;
			case 104:
				return (TraceEventSubclass)212;
			case 105:
				return (TraceEventSubclass)213;
			case 106:
				return (TraceEventSubclass)214;
			case 107:
				return (TraceEventSubclass)215;
			}
			break;
		case 112:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)216;
			case 2:
				return (TraceEventSubclass)217;
			case 3:
				return (TraceEventSubclass)218;
			case 4:
				return (TraceEventSubclass)219;
			}
			break;
		case 114:
			switch (eventSubclass)
			{
			case 1:
				return (TraceEventSubclass)221;
			case 2:
				return (TraceEventSubclass)222;
			case 3:
				return (TraceEventSubclass)223;
			case 4:
				return (TraceEventSubclass)224;
			}
			break;
		}
		return (TraceEventSubclass)0;
	}
}
