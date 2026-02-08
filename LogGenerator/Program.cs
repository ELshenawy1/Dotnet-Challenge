using LogGenerator;

const string FilePath = "server_logs.txt";
const int FileSizeInMB = 5000; // 1024 (1GB) 5000 (5GB)
const int BufferSize = 65536; // 64KB Write Buffer

Generator.Generate(FilePath, FileSizeInMB, BufferSize);