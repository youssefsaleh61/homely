using System.Text;

namespace ContainerManagerAPI.Helpers
{
    public class SseStreamWriter : Stream
    {
        private readonly Stream _destination;
        private readonly CancellationToken _ct;

        public SseStreamWriter(Stream destination, CancellationToken ct)
        {
            _destination = destination;
            _ct = ct;
        }

        public override async Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(_ct, cancellationToken);

            // 1. Get the clean text line from Docker's stream
            string logLine = Encoding.UTF8.GetString(buffer, offset, count).TrimEnd('\r', '\n');

            // 2. Format it as an SSE data frame
            byte[] sseBytes = Encoding.UTF8.GetBytes($"data: {logLine}\n\n");

            // 3. Write it directly to the network stream and force it to send instantly
            await _destination.WriteAsync(sseBytes, 0, sseBytes.Length, linkedCts.Token);
            await _destination.FlushAsync(linkedCts.Token);
        }

        // Boilerplate overrides required by the Stream base class
        public override void Write(byte[] buffer, int offset, int count) => throw new System.NotImplementedException();
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new System.NotImplementedException();
        public override long Position { get => throw new System.NotImplementedException(); set => throw new System.NotImplementedException(); }
        public override void Flush() { }
        public override int Read(byte[] buffer, int offset, int count) => throw new System.NotImplementedException();
        public override long Seek(long offset, SeekOrigin origin) => throw new System.NotImplementedException();
        public override void SetLength(long value) => throw new System.NotImplementedException();
    }
}
