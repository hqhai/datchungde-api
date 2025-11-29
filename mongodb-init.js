// MongoDB initialization script
db = db.getSiblingDB('muachungkhum');

// Create collections with validation
db.createCollection('Users', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["userName", "email", "normalizedEmail", "normalizedUserName"],
      properties: {
        userName: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        email: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        displayName: {
          bsonType: "string",
          description: "must be a string"
        },
        createdAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

db.createCollection('Groups', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["name", "creatorId"],
      properties: {
        name: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        creatorId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        createdAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

db.createCollection('GroupMembers', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["groupId", "userId", "role"],
      properties: {
        groupId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        userId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        role: {
          bsonType: "string",
          enum: ["Admin", "Member"],
          description: "must be 'Admin' or 'Member'"
        },
        joinedAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

db.createCollection('Sessions', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["groupId", "name", "buyerId", "status"],
      properties: {
        groupId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        name: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        buyerId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        status: {
          bsonType: "string",
          enum: ["Active", "Completed", "Cancelled"],
          description: "must be 'Active', 'Completed', or 'Cancelled'"
        },
        createdAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

db.createCollection('Products', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["sessionId", "name", "price", "quantity"],
      properties: {
        sessionId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        name: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        price: {
          bsonType: "decimal",
          description: "must be a decimal and is required"
        },
        quantity: {
          bsonType: "int",
          minimum: 1,
          description: "must be an integer >= 1 and is required"
        },
        createdAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

db.createCollection('ProductShares', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["productId", "userId", "shareAmount"],
      properties: {
        productId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        userId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        shareAmount: {
          bsonType: "decimal",
          description: "must be a decimal and is required"
        },
        createdAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

db.createCollection('Debts', {
  validator: {
    $jsonSchema: {
      bsonType: "object",
      required: ["sessionId", "debtorId", "creditorId", "amount", "isPaid"],
      properties: {
        sessionId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        debtorId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        creditorId: {
          bsonType: "string",
          description: "must be a string and is required"
        },
        amount: {
          bsonType: "decimal",
          description: "must be a decimal and is required"
        },
        isPaid: {
          bsonType: "bool",
          description: "must be a boolean and is required"
        },
        createdAt: {
          bsonType: "date",
          description: "must be a date"
        }
      }
    }
  }
});

// Create indexes for better performance
db.GroupMembers.createIndex({ "groupId": 1, "userId": 1 }, { unique: true });
db.Groups.createIndex({ "creatorId": 1 });
db.Sessions.createIndex({ "groupId": 1 });
db.Products.createIndex({ "sessionId": 1 });
db.ProductShares.createIndex({ "productId": 1 });
db.Debts.createIndex({ "sessionId": 1 });

print('MongoDB database "muachungkhum" initialized successfully!');