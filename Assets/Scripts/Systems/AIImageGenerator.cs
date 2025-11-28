using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using MagicTailor.Data;

namespace MagicTailor.Systems
{
    /// <summary>
    /// AI图像生成器 - 调用AI API生成服装图像
    /// </summary>
    public class AIImageGenerator : MonoBehaviour
    {
        [Header("配置")]
        public GameConfig gameConfig;
        
        [Header("生成设置")]
        public int imageWidth = 512;
        public int imageHeight = 768;
        public string basePrompt = "beautiful fashion clothing on a model, high quality, detailed, ";
        
        // 事件
        public event Action<Texture2D> OnImageGenerated;
        public event Action<string> OnGenerationFailed;
        
        /// <summary>
        /// 根据卡牌生成服装图像
        /// </summary>
        public void GenerateClothingImage(CardData[] selectedCards)
        {
            if (selectedCards == null || selectedCards.Length == 0)
            {
                OnGenerationFailed?.Invoke("没有选择卡牌");
                return;
            }
            
            string prompt = BuildPrompt(selectedCards);
            StartCoroutine(GenerateImageCoroutine(prompt));
        }
        
        /// <summary>
        /// 构建AI提示词
        /// </summary>
        string BuildPrompt(CardData[] cards)
        {
            StringBuilder promptBuilder = new StringBuilder();
            promptBuilder.Append(basePrompt);
            
            // 添加卡牌关键词
            List<string> keywords = new List<string>();
            foreach (var card in cards)
            {
                if (!string.IsNullOrEmpty(card.promptKeyword))
                {
                    keywords.Add(card.promptKeyword);
                }
            }
            
            promptBuilder.Append(string.Join(", ", keywords));
            
            // 添加质量提升词
            promptBuilder.Append(", masterpiece, best quality, ultra detailed, professional photography");
            
            return promptBuilder.ToString();
        }
        
        /// <summary>
        /// 生成图像协程
        /// </summary>
        IEnumerator GenerateImageCoroutine(string prompt)
        {
            Debug.Log($"开始生成图像，提示词: {prompt}");
            
            string apiUrl = gameConfig.aiApiUrl;
            string apiKey = gameConfig.aiApiKey;
            
            if (string.IsNullOrEmpty(apiUrl) || string.IsNullOrEmpty(apiKey))
            {
                // 如果没有配置API，使用模拟生成
                yield return StartCoroutine(SimulateImageGeneration());
                yield break;
            }
            
            // 使用单独的协程处理API请求，避免在try-catch中使用yield
            yield return StartCoroutine(ProcessAPIRequest(prompt, apiUrl, apiKey));
        }
        
        /// <summary>
        /// 处理API请求的协程
        /// </summary>
        IEnumerator ProcessAPIRequest(string prompt, string apiUrl, string apiKey)
        {
            // 构建请求数据
            var requestData = new
            {
                prompt = prompt,
                width = imageWidth,
                height = imageHeight,
                steps = 20,
                cfg_scale = 7.0f
            };
            
            string jsonData = JsonUtility.ToJson(requestData);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            
            // 创建请求
            using (UnityWebRequest request = new UnityWebRequest(apiUrl, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Authorization", $"Bearer {apiKey}");
                
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    yield return StartCoroutine(ProcessAPIResponse(request.downloadHandler.text));
                }
                else
                {
                    OnGenerationFailed?.Invoke($"API请求失败: {request.error}");
                }
            }
        }
        
        /// <summary>
        /// 处理API响应的协程
        /// </summary>
        IEnumerator ProcessAPIResponse(string responseText)
        {
            AIResponse response = null;
            
            try
            {
                response = JsonUtility.FromJson<AIResponse>(responseText);
            }
            catch (Exception e)
            {
                OnGenerationFailed?.Invoke($"解析响应失败: {e.Message}");
                yield break;
            }
            
            if (response == null)
            {
                OnGenerationFailed?.Invoke("响应解析结果为空");
                yield break;
            }
            
            if (!string.IsNullOrEmpty(response.imageBase64))
            {
                // 处理Base64图像
                ProcessBase64Image(response.imageBase64);
            }
            else if (!string.IsNullOrEmpty(response.imageUrl))
            {
                // 下载图像URL
                yield return StartCoroutine(DownloadImage(response.imageUrl));
            }
            else
            {
                OnGenerationFailed?.Invoke("API响应中没有图像数据");
            }
        }
        
        /// <summary>
        /// 处理Base64图像数据
        /// </summary>
        void ProcessBase64Image(string base64Data)
        {
            try
            {
                byte[] imageData = Convert.FromBase64String(base64Data);
                Texture2D texture = new Texture2D(imageWidth, imageHeight);
                
                if (texture.LoadImage(imageData))
                {
                    OnImageGenerated?.Invoke(texture);
                }
                else
                {
                    OnGenerationFailed?.Invoke("图像解码失败");
                }
            }
            catch (Exception e)
            {
                OnGenerationFailed?.Invoke($"Base64解码失败: {e.Message}");
            }
        }
        
        /// <summary>
        /// 下载图像
        /// </summary>
        IEnumerator DownloadImage(string imageUrl)
        {
            using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(imageUrl))
            {
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Texture2D texture = DownloadHandlerTexture.GetContent(request);
                    OnImageGenerated?.Invoke(texture);
                }
                else
                {
                    OnGenerationFailed?.Invoke($"图像下载失败: {request.error}");
                }
            }
        }
        
        /// <summary>
        /// 模拟图像生成（用于测试）
        /// </summary>
        IEnumerator SimulateImageGeneration()
        {
            Debug.Log("使用模拟图像生成");
            
            // 模拟生成时间
            yield return new WaitForSeconds(2f);
            
            // 创建一个简单的测试纹理
            Texture2D testTexture = new Texture2D(imageWidth, imageHeight);
            Color[] colors = new Color[imageWidth * imageHeight];
            
            // 创建渐变效果
            for (int y = 0; y < imageHeight; y++)
            {
                for (int x = 0; x < imageWidth; x++)
                {
                    float r = (float)x / imageWidth;
                    float g = (float)y / imageHeight;
                    float b = 0.5f;
                    colors[y * imageWidth + x] = new Color(r, g, b, 1f);
                }
            }
            
            testTexture.SetPixels(colors);
            testTexture.Apply();
            
            OnImageGenerated?.Invoke(testTexture);
        }
        
        /// <summary>
        /// AI响应数据结构
        /// </summary>
        [Serializable]
        public class AIResponse
        {
            public string imageBase64;
            public string imageUrl;
            public string error;
        }
    }
}