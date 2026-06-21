using KokoroApi.Streaming;
using Xunit;

namespace KokoroApi.UnitTests;

public class TextSegmenterTests
{
    [Fact]
    public void Buffers_until_a_terminator()
    {
        var seg = new TextSegmenter(minSegmentChars: 30, maxBufferChars: 400);
        Assert.Empty(seg.Append("no terminator yet"));
    }

    [Fact]
    public void Emits_a_segment_on_a_hard_terminator()
    {
        var seg = new TextSegmenter();
        Assert.Equal(["Hello world."], seg.Append("Hello world. "));
    }

    [Fact]
    public void Flush_returns_the_buffered_tail()
    {
        var seg = new TextSegmenter();
        seg.Append("trailing text without a terminator");
        Assert.Equal(["trailing text without a terminator"], seg.Flush());
    }

    [Fact]
    public void Comma_does_not_split_before_the_minimum_segment_length()
    {
        var seg = new TextSegmenter(minSegmentChars: 30, maxBufferChars: 400);
        Assert.Empty(seg.Append("a, b"));
    }

    [Fact]
    public void Force_flushes_the_tail_when_the_buffer_is_full()
    {
        var seg = new TextSegmenter(minSegmentChars: 5, maxBufferChars: 10);
        // No terminator, but exceeding maxBufferChars forces the tail out.
        Assert.Equal(["abcdefghijk"], seg.Append("abcdefghijk"));
    }
}
