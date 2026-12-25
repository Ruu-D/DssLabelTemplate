namespace DssLabelTemplate.Tests;

public class LabelCsvTests
{
    [Fact]
    public void TheExampleOfTheManual_HasTenColumnsAndThreeLabels()
    {
        LabelCsv csv = LabelCsv.Read(Samples.File(Samples.Csv));

        Assert.Equal(new[] { "LENGTH", "WIDTH", "ID", "XPOS", "YPOS", "ROTATION", "ORDERNO", "PW", "PH", "BARCODE1" }, csv.Columns);
        Assert.Equal(3, csv.Rows.Count);
        Assert.Equal("931", csv.Rows[0]["ID"]);
        Assert.Equal("350.2", csv.Rows[2]["PH"]);
        Assert.Equal("3629310-933", csv.Rows[1]["barcode1"]); // column names in any capitals, like the $NAME$ variables
    }

    [Theory]
    [InlineData("A\tB;C,D", '\t')]
    [InlineData("A;B;C", ';')]
    [InlineData("A,B,C", ',')]
    [InlineData("A;B,C", ';')]  // as many: the semicolon (Belgian Excel)
    [InlineData("ONECOLUMN", ',')]
    public void TheSeparator_IsTakenFromTheHeaderLine(string header, char expected)
    {
        Assert.Equal(expected, LabelCsv.DetectSeparator(header));
    }

    [Fact]
    public void AQuotedField_MayHoldTheSeparatorAndQuotes()
    {
        LabelCsv csv = LabelCsv.Parse("ID;TEXT\n1;\"a;b \"\"c\"\"\"\n", "test.csv");

        Assert.Equal("a;b \"c\"", csv.Rows[0]["TEXT"]);
    }

    [Fact]
    public void AQuoteInsideAValue_IsAnOrdinaryCharacter_AndTheNextFieldsStayInTheirColumns()
    {
        LabelCsv csv = LabelCsv.Parse("ID\tDESCRIPTION\tX\tY\n7\tDeur 18\" links\t399\t540\n8\t3/4\"\t10\t20\n", "test.csv");

        Assert.Equal("Deur 18\" links", csv.Rows[0]["DESCRIPTION"]);
        Assert.Equal("399", csv.Rows[0]["X"]);
        Assert.Equal("540", csv.Rows[0]["Y"]);
        Assert.Equal("3/4\"", csv.Rows[1]["DESCRIPTION"]);
        Assert.Equal("20", csv.Rows[1]["Y"]);
    }

    [Fact]
    public void AQuoteAfterSpacesAtTheStartOfAField_StillStartsAQuotedField()
    {
        LabelCsv csv = LabelCsv.Parse("A;B;C\n1;  \"x;y\";3\n", "test.csv");

        Assert.Equal("x;y", csv.Rows[0]["B"]);
        Assert.Equal("3", csv.Rows[0]["C"]);
    }

    [Fact]
    public void AShortLine_GetsEmptyFields_AndEmptyLinesAreSkipped()
    {
        LabelCsv csv = LabelCsv.Parse("A,B,C\r\n1,2\r\n\r\n", "test.csv");

        Assert.Single(csv.Rows);
        Assert.Equal("", csv.Rows[0]["C"]);
    }
}
