import joblib

# Load the saved model
model = joblib.load("C:\\Users\\DELL\\Desktop\\PYthon_TESts\\random_forest\\random_forest_model(m3).joblib")

# Load the vectorizer used during training (if saved separately, else you need to redefine it)
vectorizer = joblib.load("C:\\Users\\DELL\\Desktop\\PYthon_TESts\\random_forest\\vectorizer.joblib")

# Function to interact with the model
def predict_career(skill_input):
    # Transform the skill input using the same vectorizer as during training
    skill_input_transformed = vectorizer.transform([skill_input])
    
    # Predict the career using the model
    prediction = model.predict(skill_input_transformed)
    
    # Return the prediction
    return prediction

# Example: Take user input and make a prediction
user_skill = input("Enter the skill(s): ")
predicted_career = predict_career(user_skill)

# Print the predicted career
print(f"Predicted Career: {predicted_career}")