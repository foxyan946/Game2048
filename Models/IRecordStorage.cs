namespace Game2048.Models;

public interface IRecordStorage
{
    int LoadBestScore();

    void SaveBestScore(int score);
}
