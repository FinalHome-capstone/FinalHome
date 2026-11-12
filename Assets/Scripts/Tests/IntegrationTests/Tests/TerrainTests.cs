using System.Collections;
using NUnit.Framework;
using TerrainGeneration;
using UnityEngine;
using UnityEngine.TestTools;
using MiningAnimation;
using Tile;
using UnityEngine.SceneManagement;

public class TerrainTests 
{

    private GameObject terrainGen = Resources.Load<GameObject>("TerrainGen");
    private GameObject tileMiningAnimatedSquare = Resources.Load<GameObject>("TileMiningAnimationOverlay");
    //private GameObject cam = Resources.Load<GameObject>("Camera");


    //TODO: Change tests from instatiating to using the camera,terrain,etc already included in the scene
    [Test]
    public void TerrainChunkTestMine_CompleteGiveTile_Test()
    {
        
        //Arrange
        GameObject terrainGeneratorInstance = GameObject.Instantiate(terrainGen);

        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();
        TerrainOperations terrainOperations = new TerrainOperations();


        //Act
        Tile.Tile minedTile = null;
        if(terrainGeneratorInstance != null )
        {
        terrainOperations.SetTerrain(terrainGeneratorInstance);
        
        minedTile = terrainOperations.MineTile(0, 0,50);
        minedTile = terrainOperations.MineTile(0, 0,50);

        }
    
        //Assert
        Assert.IsNotNull(minedTile);

        GameObject.Destroy(terrainGeneratorInstance);
    }

    [Test]
    public void TerrainChunkTestMine_InProgressGiveNull_Test()
    {
        //Arrange
        GameObject terrainGeneratorInstance = GameObject.Instantiate(terrainGen);
        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();
        TerrainOperations terrainOperations = new TerrainOperations();


        //Act
        Tile.Tile minedTile = null;
        if(terrainGeneratorInstance != null )
        {
        terrainOperations.SetTerrain(terrainGeneratorInstance);

        minedTile = terrainOperations.MineTile(0, 0,50);
        //minedTile = terrainOperations.MineTile(0, 0,50);

        }
    
        //Assert
        Assert.IsNull(minedTile);

        GameObject.Destroy(terrainGeneratorInstance);
    }

    [Test]
    public void TerrainChunkTestMine_AfterCompleteGiveNull_Test()
    {
        //Arrange
        GameObject terrainGeneratorInstance = GameObject.Instantiate(terrainGen);
        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();
        TerrainOperations terrainOperations = new TerrainOperations();


        //Act
        Tile.Tile minedTile = null;
        if(terrainGeneratorInstance != null )
        {
        terrainOperations.SetTerrain(terrainGeneratorInstance);

        minedTile = terrainOperations.MineTile(0, 0,50);
        minedTile = terrainOperations.MineTile(0, 0,50);
        minedTile = terrainOperations.MineTile(0, 0,50);

        }
    
        //Assert
        Assert.IsNull(minedTile);

        GameObject.Destroy(terrainGeneratorInstance);
    }

    [Test]
    public void CheckIfMiningAnimationFinished_Test()
    {
        //Arrange
        GameObject tileMiningAnimation = GameObject.Instantiate(tileMiningAnimatedSquare);

        //Act
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        //Debug.Log(tileMiningAnimatedSquare.GetComponent<MiningAnimationTileHandler>().GetYScale());
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        //Debug.Log(tileMiningAnimatedSquare.GetComponent<MiningAnimationTileHandler>().GetYScale());

        //Assert
        Assert.GreaterOrEqual(tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().GetYScale(), 1);

        GameObject.Destroy(tileMiningAnimation);
    }

    [Test]
    public void CheckIfMiningAnimationUnfinished_Test()
    {
        //Arrange
        GameObject tileMiningAnimation = GameObject.Instantiate(tileMiningAnimatedSquare);

        //Act
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        //Debug.Log(tileMiningAnimatedSquare.GetComponent<MiningAnimationTileHandler>().GetYScale());

        //Assert
        Assert.Less(tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().GetYScale(), 1);

        GameObject.Destroy(tileMiningAnimation);
    }

    [UnityTest]
    public IEnumerator CheckIfMiningAnimationFinishedWithTileMinedAndPositioned_Test()
    {
        //Arrange
        SceneManager.LoadScene("Terrain");

        yield return null;

        GameObject tileMiningAnimation = GameObject.FindGameObjectWithTag("MiningAnimation");
        GameObject terrainGeneratorInstance = GameObject.FindGameObjectWithTag("TerrainGenerator");
        Camera camera = GameObject.FindAnyObjectByType<Camera>();

        tileMiningAnimation.GetComponent<SpriteRenderer>().sortingOrder = 2;
        terrainGeneratorInstance.GetComponent<TerrainGenerator>().SetSortingOrder(0);

        TerrainOperations terrainOperations = new TerrainOperations();
        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();

        Tile.Tile minedTile = null;

        int tile_x_pos = 0;
        int tile_y_pos = 0;

        camera.transform.position = new Vector3(tile_x_pos, tile_y_pos, Camera.main.transform.position.z);

        //Act
        Vector2 tilePos = new Vector2(terrainGeneratorInstance.GetComponent<TerrainGenerator>().getChunk().getTileAtChunk(0, 0).GetX(), terrainGeneratorInstance.GetComponent<TerrainGenerator>().getChunk().getTileAtChunk(0, 0).GetY());
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().PositionAtTile(tile_x_pos, tile_y_pos);

        terrainOperations.SetTerrain(terrainGeneratorInstance);

        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        minedTile = terrainOperations.MineTile(tile_x_pos, tile_y_pos,50);

        //yield return new WaitForSeconds(2);

        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        minedTile = terrainOperations.MineTile(tile_x_pos, tile_y_pos,50);


        //Assert

        Assert.IsNotNull(minedTile);
        Assert.GreaterOrEqual(tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().GetYScale(), 1);

        Vector2 expected = tilePos;
        Vector2 actual = new Vector2(tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().GetX(), tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().GetY());

        Assert.AreEqual(expected, actual);

        yield return new WaitForSeconds(5);


    }

    [Test]
    public void CheckIfMiningAnimationResets_Test()
    {
        //Arrange
        GameObject tileMiningAnimation = GameObject.Instantiate(tileMiningAnimatedSquare);

        //Act
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        
        tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().ResetMine();

        //Assert
        Assert.GreaterOrEqual(tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().GetYScale(), 0);
    }


    [Test]
    public void CorrectTileTerrainTest()
    {
       //Arrange
       //Set up the map with a specific tile at known location

       //Act
       //Get the tile at the specific location

       //Assert
       //Check if its a specific type
    }


}

