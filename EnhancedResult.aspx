<%@ Page Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="EnhancedResult.aspx.cs" Inherits="EnhancedResult" %>

<asp:Content ID="h" ContentPlaceHolderID="heading" runat="server">
    Enhanced Prediction Results
</asp:Content>

<asp:Content ID="body" ContentPlaceHolderID="body" runat="server">
    <style>
        .result-container {
            max-width: 1200px;
            margin: 0 auto;
            padding: 20px;
        }
        
        .algorithm-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 15px;
            padding: 25px;
            margin: 15px 0;
            color: white;
            box-shadow: 0 10px 30px rgba(0,0,0,0.2);
            transition: transform 0.3s ease;
        }
        
        .algorithm-card:hover {
            transform: translateY(-5px);
        }
        
        .algorithm-title {
            font-size: 24px;
            font-weight: bold;
            margin-bottom: 15px;
            text-align: center;
        }
        
        .prediction-result {
            background: rgba(255,255,255,0.1);
            border-radius: 10px;
            padding: 20px;
            margin: 10px 0;
        }
        
        .confidence-bar {
            background: rgba(255,255,255,0.2);
            border-radius: 20px;
            height: 25px;
            margin: 10px 0;
            overflow: hidden;
        }
        
        .confidence-fill {
            background: linear-gradient(90deg, #4CAF50, #8BC34A);
            height: 100%;
            border-radius: 20px;
            transition: width 0.8s ease;
            display: flex;
            align-items: center;
            justify-content: center;
            color: white;
            font-weight: bold;
        }
        
        .test-scores {
            background: #f8f9fa;
            border-radius: 15px;
            padding: 25px;
            margin: 20px 0;
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }
        
        .score-section {
            background: white;
            border-radius: 10px;
            padding: 20px;
            margin: 15px 0;
            border-left: 5px solid #28a745;
        }
        
        .score-header {
            font-size: 20px;
            font-weight: bold;
            color: #28a745;
            margin-bottom: 15px;
        }
        
        .score-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
            margin-top: 15px;
        }
        
        .score-item {
            background: #f8f9fa;
            padding: 15px;
            border-radius: 8px;
            text-align: center;
        }
        
        .score-value {
            font-size: 24px;
            font-weight: bold;
            color: #007bff;
        }
        
        .score-label {
            color: #6c757d;
            font-size: 14px;
        }
        
        .ensemble-highlight {
            background: linear-gradient(135deg, #ff6b6b 0%, #feca57 100%);
            border: 3px solid #fff;
        }
        
        .recommendation-section {
            background: linear-gradient(135deg, #74b9ff 0%, #0984e3 100%);
            color: white;
            border-radius: 15px;
            padding: 25px;
            margin: 20px 0;
        }
        
        .recommendation-title {
            font-size: 22px;
            font-weight: bold;
            margin-bottom: 15px;
            text-align: center;
        }
        
        .course-list {
            list-style: none;
            padding: 0;
        }
        
        .course-item {
            background: rgba(255,255,255,0.1);
            margin: 8px 0;
            padding: 12px 20px;
            border-radius: 25px;
            border-left: 4px solid #fff;
        }
        
        @media (max-width: 768px) {
            .result-container {
                padding: 10px;
            }
            
            .algorithm-card {
                padding: 15px;
            }
            
            .score-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <div class="result-container">
        <!-- Test Scores Section -->
        <div class="test-scores">
            <h2 style="text-align: center; color: #333; margin-bottom: 25px;">📊 Your Test Performance</h2>
            
            <div class="score-section">
                <div class="score-header">🎯 Aptitude Test</div>
                <div class="score-grid">
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="score" runat="server"></asp:Label>/<asp:Label ID="total" runat="server"></asp:Label></div>
                        <div class="score-label">Score</div>
                    </div>
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="aq" runat="server"></asp:Label></div>
                        <div class="score-label">Answered</div>
                    </div>
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="uq" runat="server"></asp:Label></div>
                        <div class="score-label">Unanswered</div>
                    </div>
                </div>
            </div>

            <div class="score-section">
                <div class="score-header">🔢 Mathematics Test</div>
                <div class="score-grid">
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="score1" runat="server"></asp:Label>/<asp:Label ID="total1" runat="server"></asp:Label></div>
                        <div class="score-label">Score</div>
                    </div>
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="aq1" runat="server"></asp:Label></div>
                        <div class="score-label">Answered</div>
                    </div>
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="uq1" runat="server"></asp:Label></div>
                        <div class="score-label">Unanswered</div>
                    </div>
                </div>
            </div>

            <div class="score-section">
                <div class="score-header">📚 English Test</div>
                <div class="score-grid">
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="score2" runat="server"></asp:Label>/<asp:Label ID="total2" runat="server"></asp:Label></div>
                        <div class="score-label">Score</div>
                    </div>
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="aq2" runat="server"></asp:Label></div>
                        <div class="score-label">Answered</div>
                    </div>
                    <div class="score-item">
                        <div class="score-value"><asp:Label ID="uq2" runat="server"></asp:Label></div>
                        <div class="score-label">Unanswered</div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Algorithm Predictions Section -->
        <h2 style="text-align: center; color: #333; margin: 30px 0;">🤖 AI Algorithm Predictions</h2>
        
        <!-- Naive Bayes -->
        <div class="algorithm-card">
            <div class="algorithm-title">🧠 Naive Bayes Classifier</div>
            <div class="prediction-result">
                <strong>Prediction:</strong> <asp:Label ID="nbPrediction" runat="server"></asp:Label><br/>
                <strong>Confidence:</strong> <asp:Label ID="nbConfidence" runat="server"></asp:Label>%
                <div class="confidence-bar">
                    <div class="confidence-fill" id="nbBar" style="width: 0%;">
                        <span><asp:Label ID="nbConfidenceBar" runat="server"></asp:Label>%</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- Linear Regression -->
        <div class="algorithm-card">
            <div class="algorithm-title">📈 Linear Regression</div>
            <div class="prediction-result">
                <strong>Prediction:</strong> <asp:Label ID="lrPrediction" runat="server"></asp:Label><br/>
                <strong>Confidence:</strong> <asp:Label ID="lrConfidence" runat="server"></asp:Label>%
                <div class="confidence-bar">
                    <div class="confidence-fill" id="lrBar" style="width: 0%;">
                        <span><asp:Label ID="lrConfidenceBar" runat="server"></asp:Label>%</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- KNN -->
        <div class="algorithm-card">
            <div class="algorithm-title">🎯 K-Nearest Neighbors</div>
            <div class="prediction-result">
                <strong>Prediction:</strong> <asp:Label ID="knnPrediction" runat="server"></asp:Label><br/>
                <strong>Confidence:</strong> <asp:Label ID="knnConfidence" runat="server"></asp:Label>%
                <div class="confidence-bar">
                    <div class="confidence-fill" id="knnBar" style="width: 0%;">
                        <span><asp:Label ID="knnConfidenceBar" runat="server"></asp:Label>%</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- Ensemble (Highlighted) -->
        <div class="algorithm-card ensemble-highlight">
            <div class="algorithm-title">🏆 Ensemble Method (Recommended)</div>
            <div class="prediction-result">
                <strong>Final Prediction:</strong> <asp:Label ID="ensemblePrediction" runat="server"></asp:Label><br/>
                <strong>Confidence:</strong> <asp:Label ID="ensembleConfidence" runat="server"></asp:Label>%
                <div class="confidence-bar">
                    <div class="confidence-fill" id="ensembleBar" style="width: 0%;">
                        <span><asp:Label ID="ensembleConfidenceBar" runat="server"></asp:Label>%</span>
                    </div>
                </div>
            </div>
        </div>

        <!-- Recommendations -->
        <div class="recommendation-section">
            <div class="recommendation-title">🎓 Recommended Higher Education Paths</div>
            <asp:Label ID="recommendationsList" runat="server"></asp:Label>
        </div>
    </div>

    <script>
        // Animate confidence bars
        window.onload = function() {
            setTimeout(function() {
                var nbConf = '<%= nbConfidenceBar.Text %>';
                var lrConf = '<%= lrConfidenceBar.Text %>';
                var knnConf = '<%= knnConfidenceBar.Text %>';
                var ensConf = '<%= ensembleConfidenceBar.Text %>';
                
                document.getElementById('nbBar').style.width = nbConf + '%';
                document.getElementById('lrBar').style.width = lrConf + '%';
                document.getElementById('knnBar').style.width = knnConf + '%';
                document.getElementById('ensembleBar').style.width = ensConf + '%';
            }, 500);
        };
    </script>
</asp:Content>