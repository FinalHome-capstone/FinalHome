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
        TerrainOperations terrainOperations = new TerrainOperations();
        GameObject tileMiningAnim = GameObject.Instantiate(tileMiningAnimatedSquare);
        GameObject terrainGeneratorInstance = GameObject.Instantiate(terrainGen);

        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();

        int tile_x = 0;
        int tile_y = 0;

        terrainOperations.SetMiningAnimationHandler(tileMiningAnim.GetComponent<MiningAnimationTileHandler>());
        terrainOperations.SetTerrain(terrainGeneratorInstance);

        //Act
        //tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        terrainOperations.MineTile(tile_x,tile_y,0.5f);
        terrainOperations.MineTile(tile_x,tile_y,0.5f);

        //Debug.Log(tileMiningAnim.GetComponent<MiningAnimationTileHandler>().GetYScale());

        //Assert
        Assert.IsTrue(terrainOperations.IsMiningAnimationFinished());
    }

    [Test]
    public void CheckIfMiningAnimationUnfinished_Test()
    {
        //Arrange
        TerrainOperations terrainOperations = new TerrainOperations();
        GameObject tileMiningAnim = GameObject.Instantiate(tileMiningAnimatedSquare);
        GameObject terrainGeneratorInstance = GameObject.Instantiate(terrainGen);

        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();
        terrainOperations.SetTerrain(terrainGeneratorInstance);
        terrainOperations.SetMiningAnimationHandler(tileMiningAnim.GetComponent<MiningAnimationTileHandler>());

        int tile_x = 0;
        int tile_y = 0;

        //Act
        //tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        terrainOperations.MineTile(tile_x,tile_y,0.2f);
        //Debug.Log(tileMiningAnimatedSquare.GetComponent<MiningAnimationTileHandler>().GetYScale());

        //Assert
        Assert.IsFalse(terrainOperations.IsMiningAnimationFinished());

    }

    [UnityTest]
    public IEnumerator CheckIfMiningAnimationFinishedWithTileMinedAndPositioned_Test()
    {
        //Arrange
        SceneManager.LoadScene("Terrain");

        yield return null;

        GameObject terrainGeneratorInstance = GameObject.FindGameObjectWithTag("TerrainGenerator");
        GameObject tileMiningAnim = GameObject.FindGameObjectWithTag("MiningAnimation");

        Camera camera = GameObject.FindAnyObjectByType<Camera>();

        terrainGeneratorInstance.GetComponent<TerrainGenerator>().SetSortingOrder(0);

        TerrainOperations terrainOperations = new TerrainOperations();
        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();

        Tile.Tile minedTile = null;

        int tile_x_pos = 0;
        int tile_y_pos = 0;

        camera.transform.position = new Vector3(tile_x_pos, tile_y_pos, Camera.main.transform.position.z);

        terrainOperations.SetTerrain(terrainGeneratorInstance);
        terrainOperations.SetMiningAnimationHandler(tileMiningAnim.GetComponent<MiningAnimationTileHandler>());

        //Act
        Vector2 tilePos = new Vector2(terrainGeneratorInstance.GetComponent<TerrainGenerator>().getChunk().getTileAtChunk(0, 0).GetX(), terrainGeneratorInstance.GetComponent<TerrainGenerator>().getChunk().getTileAtChunk(0, 0).GetY());
        //tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().PositionAtTile(tile_x_pos, tile_y_pos);

        //tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        minedTile = terrainOperations.MineTile(tile_x_pos, tile_y_pos,0.5f);

        //tileMiningAnimation.GetComponent<MiningAnimationTileHandler>().Mine(50);
        minedTile = terrainOperations.MineTile(tile_x_pos, tile_y_pos,0.5f);


        //Assert

        Assert.IsNotNull(minedTile);
        Assert.IsTrue(terrainOperations.IsMiningAnimationFinished());

        Vector2 expected = tilePos;
        Vector2 actual = new Vector2(terrainOperations.GetMiningAnimationXPos(), terrainOperations.GetMiningAnimationYPos());

        Assert.AreEqual(expected, actual);
        Assert.IsTrue(terrainGeneratorInstance.GetComponent<TerrainGenerator>().IsTileNull(tile_x_pos, tile_y_pos));

        yield return new WaitForSeconds(5);

    }


    [Test]
    public void CheckIfMiningAnimationResets_Test()
    {
        //Arrange
        TerrainOperations terrainOperations = new TerrainOperations();
        GameObject tileMiningAnim = GameObject.Instantiate(tileMiningAnimatedSquare);
        GameObject terrainGeneratorInstance = GameObject.Instantiate(terrainGen);

        terrainGeneratorInstance.GetComponent<TerrainGenerator>().GenerateTerrain();

        terrainOperations.SetTerrain(terrainGeneratorInstance);
        terrainOperations.SetMiningAnimationHandler(tileMiningAnim.GetComponent<MiningAnimationTileHandler>());

        //Act
        terrainOperations.MineTile(0, 0, 50);
        terrainOperations.MineTile(0, 0, 50);

        terrainOperations.ResetMineAnimation();

        //Assert
        Assert.IsFalse(terrainOperations.IsMiningAnimationFinished());
    }


    [UnityTest]
    public void PlayerMinesCorrectTileTest()
    {
        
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


    [Test]
    public void CorrectTileHighlightTest()
    {
        
    }

     

}

