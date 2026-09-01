using SDL3;

class Audio : IDisposable
{
    readonly nint stream;

    public Audio(int samplingRate)
    {
        var spec = new SDL.AudioSpec
        {
            Format = SDL.AudioFormat.AudioF32LE,
            Channels = 2,
            Freq = samplingRate,
        };

        stream = SDL.OpenAudioDeviceStream(
                SDL.AudioDeviceDefaultPlayback,
                spec,
                null,
                (nint)null
            );
        if (stream == 0)
            throw new InvalidOperationException(SDL.GetError());

        if (!SDL.ResumeAudioStreamDevice(stream))
            throw new InvalidOperationException(SDL.GetError());
    }

    public void Dispose()
    {
        SDL.DestroyAudioStream(stream);
    }

    public void Submit(ReadOnlySpan<float> samples)
    {
        if (samples.IsEmpty) return;

        unsafe
        {
            fixed (float* ptr = samples)
            {
                var byteLength = samples.Length * sizeof(float);
                if (!SDL.PutAudioStreamData(stream, (nint)ptr, byteLength))
                    throw new InvalidOperationException(SDL.GetError());
            }
        }
    }
}
