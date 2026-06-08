using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.CellStorage;
using Cobalt.OneNotePropertiesX;

namespace Cobalt;

public class OneNoteCellGraph : CellGraphNew
{
	public class OneNoteCellNode : CellGraphCellNode, IDiagnosticDumpable
	{
		public FormattedString DiagnosticDumpName => "Cell";

		public OneNoteCellNode(CellId cellId)
			: base(cellId)
		{
		}

		public override CellGraphObjectNode LoadObject(CellId cellId, CellObject cellObject)
		{
			throw new NotImplementedException();
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("Member", "Value");
			diagnosticDumpTable.AddRow("CellId", base.CellId.Value);
			diagnosticDumpTable.AddRow("CurrentRevisionId", base.CurrentRevisionId.Value);
			return diagnosticDumpTable;
		}
	}

	public class OneNoteObjectNode : CellGraphObjectNode, IDiagnosticDumpable
	{
		[Flags]
		private enum ClassType
		{
			Unknown = 0,
			Binary = 0x10000,
			PropertySet = 0x20000,
			GraphNode = 0x40000,
			FileData = 0x80000,
			Shared = 0x100000,
			RuntimeOnly = 0x200000,
			WordEditorOnly = 0x40000000
		}

		public uint Jcid
		{
			get
			{
				Atom atom = LoadData((PartitionId)4);
				if (atom == null)
				{
					return 0u;
				}
				uint num = new CobaltBinaryReader(atom).ReadUInt32();
				return num & 0xFFFF;
			}
		}

		public string NodeDescription
		{
			get
			{
				Atom atom = LoadData((PartitionId)4);
				if (atom == null)
				{
					return "Unknown";
				}
				uint num = new CobaltBinaryReader(atom).ReadUInt32();
				uint key = num & 0xFFFF;
				string value;
				if ((num & 0x40000000) != 0)
				{
					if (WacWordJcidToDescription.TryGetValue(key, out value))
					{
						return value;
					}
				}
				else if (JcidToDescription.TryGetValue(key, out value))
				{
					return value;
				}
				return "Unknown";
			}
		}

		public FormattedString DiagnosticDumpName => "OneNote Object Node";

		public OneNoteObjectNode(ObjectId objectId)
			: base(objectId)
		{
		}

		public Dictionary<uint, string> GetPropertySet()
		{
			Atom atom = LoadData(PartitionId.Default);
			if (atom == null)
			{
				throw new InvalidOperationException();
			}
			return PropertySetTransform.BinaryToDictionary(new StreamFromBytes(atom), (from node in base.Children.OfType<CellGraphObjectNode>()
				select node.ObjectId).ToList(), (from node in base.Children.OfType<CellGraphCellNode>()
				select node.CellId).ToList());
		}

		protected override Atom SaveData()
		{
			throw new NotImplementedException();
		}

		protected override NodeContents GetContents2()
		{
			throw new NotImplementedException();
		}

		public object ToDiagnosticDump()
		{
			try
			{
				DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable("PropertyId", "Value");
				diagnosticDumpTable.AddRow("Id", base.ObjectId);
				diagnosticDumpTable.AddRow("Jcid", Jcid);
				Atom atom = LoadData(PartitionId.Default);
				if (atom == null)
				{
					return "Error";
				}
				Dictionary<uint, string> dictionary = PropertySetTransform.BinaryToDictionary(new StreamFromBytes(atom), (from node in base.Children.OfType<CellGraphObjectNode>()
					select node.ObjectId).ToList(), (from node in base.Children.OfType<CellGraphCellNode>()
					select node.CellId).ToList());
				foreach (KeyValuePair<uint, string> item in dictionary)
				{
					uint key = item.Key;
					string value = item.Value;
					diagnosticDumpTable.AddRow(OneNoteProperties.GetPropertyName(key), value);
				}
				return diagnosticDumpTable;
			}
			catch (Exception)
			{
				return "Error decoding propertyset";
			}
		}
	}

	private static readonly Dictionary<uint, string> JcidToDescription = new Dictionary<uint, string>
	{
		{ 0u, "Nil" },
		{ 1u, "PersistablePropertyContainer" },
		{ 2u, "DefaultGraphSpaceChildNode" },
		{ 3u, "RootNode" },
		{ 4u, "NotebookFolderNode" },
		{ 5u, "SectionFileNode" },
		{ 6u, "GraphNode" },
		{ 7u, "SectionNode" },
		{ 8u, "PageSeriesNode" },
		{ 9u, "SeriesInfoNode" },
		{ 10u, "TitleBarNodeV1_NOTSUPPORTED" },
		{ 11u, "PageNode" },
		{ 12u, "OutlineNode" },
		{ 13u, "OutlineElementNode" },
		{ 14u, "RichTextOENode" },
		{ 15u, "FlowRegionNode" },
		{ 16u, "RichTextNode" },
		{ 17u, "ImageNode" },
		{ 18u, "NumberListNode" },
		{ 19u, "InkListNode_NOTSUPPORTED" },
		{ 20u, "InkNode" },
		{ 21u, "JotWetInkNode" },
		{ 22u, "PictureContainer" },
		{ 23u, "InkObject" },
		{ 24u, "ViewFlowRegionNode" },
		{ 25u, "OutlineGroup" },
		{ 26u, "SectionDataNode" },
		{ 27u, "AudioRecordingNode" },
		{ 28u, "SpellingTextSpanPropertySet" },
		{ 29u, "HorizRuleNode" },
		{ 30u, "ErrorPlaceHolderNode" },
		{ 31u, "NoViewNode" },
		{ 32u, "NoSubspacePageNode_NOTUSED" },
		{ 33u, "InkNode2" },
		{ 34u, "TableNode" },
		{ 35u, "TableRowNode" },
		{ 36u, "TableCellNode" },
		{ 37u, "InkBlob" },
		{ 38u, "InkSpaceBlob" },
		{ 39u, "InkEndOfLineBlob" },
		{ 40u, "InkPlaceHolderBlob" },
		{ 41u, "ClippingNode" },
		{ 42u, "ClippingContainer" },
		{ 43u, "SectionProxyNode" },
		{ 44u, "TitleNode" },
		{ 45u, "NotebookFolderProxyNode" },
		{ 46u, "PageProxyNode_NOTUSED" },
		{ 47u, "GraphSpaceNode" },
		{ 48u, "PageMetaData" },
		{ 49u, "SectionMetaData" },
		{ 50u, "FolderMetaData" },
		{ 51u, "NotebookMetaData" },
		{ 52u, "RootMetaData" },
		{ 53u, "EmbeddedFileNode" },
		{ 54u, "EmbeddedFileContainer" },
		{ 55u, "PageManifestNode" },
		{ 56u, "ConflictPageMetaData" },
		{ 57u, "PictureContainer14" },
		{ 58u, "XPSContainer" },
		{ 59u, "Ink14Object" },
		{ 60u, "VersionHistoryContent" },
		{ 61u, "VersionProxy" },
		{ 62u, "TemplateMetaData" },
		{ 63u, "PersistableEncryptionKey" },
		{ 64u, "DelayedMerge" },
		{ 65u, "BrowserClientId" },
		{ 66u, "MergeRequest" },
		{ 67u, "NoteTagSharedDefinitionContainer" },
		{ 68u, "RevisionMetaData" },
		{ 69u, "VersionHistoryProxy" },
		{ 70u, "VersionHistoryMetaData" },
		{ 71u, "Stroke14Object" },
		{ 72u, "Stroke14PropertiesObject" },
		{ 73u, "NoteTagPropertyContainer" },
		{ 74u, "FileAttachmentPropertyContainer" },
		{ 75u, "InvitationPropertyContainer" },
		{ 76u, "TextRunDataObject_DEPRECATED" },
		{ 77u, "ParagraphStyleObject" },
		{ 78u, "TextRunMathDataObject_DEPRECATED" },
		{ 79u, "LinkedNotesPropertyContainer" },
		{ 80u, "UserNameObject" }
	};

	private static readonly Dictionary<uint, string> WacWordJcidToDescription = new Dictionary<uint, string>
	{
		{ 71u, "WordUnsupportedObject" },
		{ 72u, "WordSectionNode" },
		{ 81u, "ConflictContentNode" }
	};

	public OneNoteCellGraph(CellDataElementGraph graph)
		: base(graph)
	{
	}

	protected override CellGraphCellNode OnLoadCell(CellId cellId)
	{
		return new OneNoteCellNode(cellId);
	}
}
