using System.Collections.Generic;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class SchemaAnnotation
{
	private enum Color
	{
		Grey,
		Black
	}

	private Dictionary<XmlSchemaType, object> _recursiveTypes;

	private Dictionary<XmlSchemaType, Color> _graphColoring;

	internal Dictionary<XmlSchemaType, object> RecursiveTypes => _recursiveTypes;

	internal SchemaAnnotation()
	{
		_recursiveTypes = new Dictionary<XmlSchemaType, object>();
	}

	internal void AnnotateSchemas(SchemaNavigator schemaNavigator)
	{
		_graphColoring = new Dictionary<XmlSchemaType, Color>();
		ULS.SendTraceTag(1831958115u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Entering annotating schemas.");
		try
		{
			DepthFirstVisit(schemaNavigator);
		}
		finally
		{
			ULS.SendTraceTag(1831958116u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Recursion: Leaving annotating schemas.");
		}
	}

	private void VisitNode(SchemaNavigator currentNavigator)
	{
		if (_graphColoring.TryGetValue(currentNavigator.SchemaType, out var value))
		{
			if (value == Color.Grey && !_recursiveTypes.ContainsKey(currentNavigator.SchemaType))
			{
				_recursiveTypes.Add(currentNavigator.SchemaType, null);
			}
		}
		else
		{
			DepthFirstVisit(currentNavigator);
		}
	}

	private void DepthFirstVisit(SchemaNavigator iteratingNavigator)
	{
		_ = iteratingNavigator.SchemaObject;
		if (iteratingNavigator.SchemaType != null)
		{
			_graphColoring.Add(iteratingNavigator.SchemaType, Color.Grey);
		}
		if (iteratingNavigator.MoveToFirstChild())
		{
			do
			{
				if (!iteratingNavigator.IsFromWildcardExpansion)
				{
					VisitNode(iteratingNavigator);
				}
			}
			while (iteratingNavigator.MoveToNext());
			iteratingNavigator.MoveToParent();
		}
		if (iteratingNavigator.MoveToFirstAttribute())
		{
			do
			{
				if (!iteratingNavigator.IsFromWildcardExpansion)
				{
					VisitNode(iteratingNavigator);
				}
			}
			while (iteratingNavigator.MoveToNextAttribute());
			iteratingNavigator.MoveToParent();
		}
		if (iteratingNavigator.SchemaType != null)
		{
			_graphColoring[iteratingNavigator.SchemaType] = Color.Black;
		}
	}
}
