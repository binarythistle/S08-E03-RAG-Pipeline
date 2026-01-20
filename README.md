# S08E03 - RAG Pipeline

> [!CAUTION]
> This project us under current development and is subject to rapid change, as well as feature-set changes.

## About

This is project implements a simeple _Retrieval Augmented Generation_ pipeline that:

- Reads in "large" source files
- Breaks them in to chucks (by size)
- Generates _embeddings_ using a 3rd party service ([VoyageAI](https://www.voyageai.com/))
- Stores embeddings in a _vector database_ (PostgreSQL with `pgvector`)
- Stores additional metadata in the DB
- Provides a search API that allows for 2 types of search:
  - Semantic - uses embeddings only to generate search results
  - Hybrid - this uses semantic searching as well as _full-text_ search


## Set up

